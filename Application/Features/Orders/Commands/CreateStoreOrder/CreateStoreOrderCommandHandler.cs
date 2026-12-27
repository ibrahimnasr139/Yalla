using Application.Contracts.Abstractions;
using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;
using Application.Contracts.ExternalServices.Google.Routes;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRoute;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;
using Application.Contracts.Geographic;
using Application.Contracts.Notifications;
using Application.Contracts.Repositories;
using Application.Features.Captains.Dtos;
using Application.Features.Orders.Dtos;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Orders.Commands.CreateStoreOrder
{
    internal sealed class CreateStoreOrderCommandHandler : IRequestHandler<CreateStoreOrderCommand, OneOf<Guid, Error>>
    {
        public const double searchRadiusMeters = 10_000;
        private readonly IStoreDeliveryOrderRepository _storeDeliveryOrderRepository;
        private readonly ICaptainLocationIndexService _captainLocationIndexService;
        private readonly IOrderCaptainOfferRepository _orderCaptainOfferRepository;
        private readonly IOrderHubNotificationService _orderHubNotificationService;
        private readonly IOrderAttachmentRepository _orderAttachmentRepository;
        private readonly IOrderPaymentRepository _orderPaymentRepository;
        private readonly IDeliveryFeeCalculator _deliveryFeeCalculator;
        private readonly IFileUploadRepository _fileUploadRepository;
        private readonly IPassengerRepository _passengerRepository;
        private readonly IGoogleRoutesService _googleRoutesService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICaptainRepository _captainRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IH3SearchService _h3SearchService;
        private readonly ICartRepository _cartRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreateStoreOrderCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            IOrderRepository orderRepository, IStoreDeliveryOrderRepository storeDeliveryOrderRepository, IMapper mapper,
            IPassengerRepository passengerRepository, IOrderPaymentRepository orderPaymentRepository, IUnitOfWork unitOfWork,
            IStoreRepository storeRepository, IGoogleRoutesService googleRoutesService, IFileUploadRepository fileUploadRepository,
            IDeliveryFeeCalculator deliveryFeeCalculator, IOrderAttachmentRepository orderAttachmentRepository,
            ICartRepository cartRepository, IH3SearchService h3SearchService, ICaptainRepository captainRepository,
            ICaptainLocationIndexService captainLocationIndexService, IOrderHubNotificationService orderHubNotificationService,
            IOrderCaptainOfferRepository orderCaptainOfferRepository)
        {
            _storeDeliveryOrderRepository = storeDeliveryOrderRepository;
            _captainLocationIndexService = captainLocationIndexService;
            _orderCaptainOfferRepository = orderCaptainOfferRepository;
            _orderHubNotificationService = orderHubNotificationService;
            _orderAttachmentRepository = orderAttachmentRepository;
            _orderPaymentRepository = orderPaymentRepository;
            _deliveryFeeCalculator = deliveryFeeCalculator;
            _fileUploadRepository = fileUploadRepository;
            _passengerRepository = passengerRepository;
            _googleRoutesService = googleRoutesService;
            _captainRepository = captainRepository;
            _h3SearchService = h3SearchService;
            _storeRepository = storeRepository;
            _orderRepository = orderRepository;
            _cartRepository = cartRepository;
            _currentUser = currentUser;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<OneOf<Guid, Error>> Handle(CreateStoreOrderCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            if (request.ServiceType is not ServiceType.STORE_DELIVERY)
                return OrderErrors.InvalidServiceType;

            var passenger = await _passengerRepository.GetPassengerByUserIdAsync(userId, cancellationToken);
            if (passenger is null)
                return PassengerErrors.PassengerNotFound;

            var existingOrder = await _orderRepository.GetOrderByIdempotencyKeyAsync(passenger.Id, request.IdempotencyKey, cancellationToken);
            if (existingOrder is not null)
                return OrderErrors.DuplicateOrder;

            var isMenuOrder = request.Items is null || request.Items.Count == 0;
            Store? store = null;
            Cart? cart = null;
            var deliveryItems = new List<DeliveryItem>();

            if (!isMenuOrder)
                deliveryItems = _mapper.Map<List<DeliveryItem>>(request.Items);
            else
            {
                if (string.IsNullOrWhiteSpace(request.StoreId))
                    return StoreErrors.StoreNotFound;

                store = await _storeRepository.GetStoreByGoogleIdAsync(request.StoreId, cancellationToken);
                if (store is null)
                    return StoreErrors.StoreNotFound;

                if (store.Category != request.StoreCategory)
                    return StoreErrors.InvalidStoreCategory;

                cart = await _cartRepository.GetCartAsync(passenger.Id, store.Id, cancellationToken);
                if (cart is null || cart.CartItems.Count == 0)
                    return CartErrors.CartNotFoundOrEmpty;

                if (cart.CartItems.Any(ci => !ci.MenuItem.IsActive || !ci.MenuItem.IsAvailable))
                    return CartErrors.CartContainsUnavailableItems;

                deliveryItems = cart.CartItems.Select(ci => new DeliveryItem
                {
                    Name = ci.MenuItem.Name,
                    Details = ci.MenuItem.Description,
                    Quantity = ci.Quantity,
                    Notes = ci.Notes,
                    MenuItemId = ci.MenuItemId,
                    EstimatedUnitPricePiastres = ci.MenuItem.BasePricePiastres,
                }).ToList();
            }

            if (!(ValidLocationHelper.IsValidLocation(request.Pickup.Location.Latitude, request.Pickup.Location.Longitude)))
                return OrderErrors.InvalidPickupLocation;

            if (!ValidLocationHelper.IsValidLocation(request.Destination.Location.Latitude, request.Destination.Location.Longitude))
                return OrderErrors.InvalidDestinationLocation;

            var searchCells = _h3SearchService.GetCellsCoveringRadius(request.Pickup.Location.Latitude, request.Pickup.Location.Longitude, searchRadiusMeters, 9);

            var attachmentIds = request.AttachmentFileIds?.Distinct().ToList() ?? [];
            if (request.AttachmentFileIds is not null && attachmentIds.Count != request.AttachmentFileIds.Count)
                return FileErrors.InvalidAttachments;

            if (attachmentIds.Count > 0)
            {
                var files = await _fileUploadRepository.GetFilesByIdsAsync(attachmentIds, userId, cancellationToken);
                if (files.Count != attachmentIds.Count)
                    return FileErrors.InvalidAttachments;
            }

            var route = await _googleRoutesService.ComputeRouteAsync(
                new ComputeRouteRequest
                {
                    Origin = new RouteLocation(request.Pickup.Location.Latitude, request.Pickup.Location.Longitude),
                    Destination = new RouteLocation(request.Destination.Location.Latitude, request.Destination.Location.Longitude)
                },
                cancellationToken
            );
            var routeData = route.Routes.FirstOrDefault();
            if (routeData is null)
                return OrderErrors.RouteNotFound;

            if (!GoogleDurationHelper.TryParse(routeData.Duration, out var durationSeconds))
                return OrderErrors.InvalidRouteDuration;

            if (!_deliveryFeeCalculator.IsWithinDeliveryRange(routeData.DistanceMeters))
                return OrderErrors.DeliveryOutOfRange;

            var order = _mapper.Map<Domain.Entities.Order>(request);
            order.PassengerId = passenger.Id;
            order.EstimatedDistanceMeters = routeData.DistanceMeters;
            order.EstimatedDurationSeconds = durationSeconds;

            var storeDeliveryOrder = _mapper.Map<StoreDeliveryOrder>(request);
            storeDeliveryOrder.OrderId = order.Id;
            storeDeliveryOrder.StoreId = store?.Id;
            storeDeliveryOrder.CartId = cart?.Id;
            storeDeliveryOrder.StoreNameSnapshot = store?.Name ?? request.Pickup.Label;
            storeDeliveryOrder.StorePhoneSnapshot = store?.Phone;
            storeDeliveryOrder.Source = isMenuOrder ? SourceType.MENU : SourceType.FREE_TEXT;
            storeDeliveryOrder.DeliveryItems = deliveryItems;

            var orderPayments = request.Payments.Select(payment => new OrderPayment
            {
                Purpose = payment.Purpose,
                Method = payment.Method,
                OrderId = order.Id
            }).ToList();

            var attachments = attachmentIds.Select(fileId => new OrderAttachment
            {
                OrderId = order.Id,
                FileId = fileId
            }).ToList();

            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                await _orderRepository.CreateOrderAsync(order, cancellationToken);
                await _storeDeliveryOrderRepository.CreateStoreDeliveryOrderAsync(storeDeliveryOrder, cancellationToken);
                await _orderPaymentRepository.CreateOrderPaymentsAsync(orderPayments, cancellationToken);
                if (attachments.Count > 0)
                    await _orderAttachmentRepository.CreateOrderAttachmentsAsync(attachments, cancellationToken);

                if (cart is not null)
                    cart.Status = CartStatus.CONVERTED;

                await _unitOfWork.CommitTransactionAsync(cancellationToken);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }

            var captainIds = await _captainLocationIndexService.GetCaptainIdsByCellsAsync(searchCells, cancellationToken);
            var eligibleCaptainIds = await _captainRepository.GetEligibleCaptainIdsAsync(captainIds, cancellationToken);
            var locations = await _captainLocationIndexService.GetCaptainLocationsAsync(eligibleCaptainIds, cancellationToken);

            var nearbyCaptains = locations
                .Where(location => HaversineDistanceHelper.CalculateDistanceMeters
                (
                    request.Pickup.Location.Latitude,
                    request.Pickup.Location.Longitude,
                    location.Latitude,
                    location.Longitude
                ) <= searchRadiusMeters).ToArray();

            var bestCaptains = Array.Empty<(CaptainLocationDto Captain, int DistanceMeters, int DurationSeconds)>();
            if (nearbyCaptains.Length > 0)
            {
                var origins = nearbyCaptains
                    .Select(captain => new RouteLocation(captain.Latitude, captain.Longitude)).ToArray();

                var matrixRequest = new RouteMatrixMultipleOriginsRequest
                {
                    Origins = origins,
                    Destinations =
                    [
                        new RouteLocation( request.Pickup.Location.Latitude, request.Pickup.Location.Longitude)
                    ]
                };

                var matrixResults = await _googleRoutesService.ComputeRouteMatrixAsync(matrixRequest, cancellationToken);
                var rankedCaptains = new List<(CaptainLocationDto Captain, int DistanceMeters, int DurationSeconds)>();

                foreach (var result in matrixResults)
                {
                    if (result.OriginIndex < 0 || result.OriginIndex >= nearbyCaptains.Length)
                        continue;

                    if (result.DestinationIndex != 0)
                        continue;

                    if (result.Status?.Code != 0)
                        continue;

                    if (result.Condition != "ROUTE_EXISTS")
                        continue;

                    if (result.DistanceMeters is null || string.IsNullOrWhiteSpace(result.Duration))
                        continue;

                    if (!GoogleDurationHelper.TryParse(result.Duration, out var captainDurationSeconds))
                        continue;

                    var captain = nearbyCaptains[result.OriginIndex];

                    rankedCaptains.Add((captain, result.DistanceMeters.Value, captainDurationSeconds));
                }

                bestCaptains = rankedCaptains
                    .OrderBy(c => c.DurationSeconds)
                    .ThenBy(c => c.DistanceMeters)
                    .Take(3)
                    .ToArray();
            }
            //if (bestCaptains.Length > 0)
            //{
            //    var orderCaptainOffers = bestCaptains
            //        .Select(captain => new OrderCaptainOffer
            //        {
            //            OrderId = order.Id,
            //            CaptainId = captain.Captain.CaptainId,
            //            PassengerOfferedFarePiastres = _deliveryFeeCalculator.Calculate(routeData.DistanceMeters),
            //        }).ToList();

            //    await _unitOfWork.BeginTransactionAsync(cancellationToken);
            //    try
            //    {
            //        await _orderCaptainOfferRepository.CreateOrderCaptainOffersAsync(orderCaptainOffers, cancellationToken);
            //        await _unitOfWork.CommitTransactionAsync(cancellationToken);
            //    }
            //    catch
            //    {
            //        await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            //        throw;
            //    }
            //}

            if (bestCaptains.Length > 0)
            {
                var orderCaptainOffers = bestCaptains
                    .Select(captain => new OrderCaptainOffer
                    {
                        OrderId = order.Id,
                        CaptainId = captain.Captain.CaptainId,
                        PassengerOfferedFarePiastres = _deliveryFeeCalculator.Calculate(routeData.DistanceMeters),
                    }).ToList();

                await _unitOfWork.BeginTransactionAsync(cancellationToken);
                try
                {
                    await _orderCaptainOfferRepository.CreateOrderCaptainOffersAsync(orderCaptainOffers, cancellationToken);
                    await _unitOfWork.CommitTransactionAsync(cancellationToken);
                }
                catch
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    throw;
                }

                var captainRoutes = bestCaptains.ToDictionary(captain => captain.Captain.CaptainId);
                foreach (var offer in orderCaptainOffers)
                {
                    var captain = captainRoutes[offer.CaptainId];

                    var openOffer = new OpenOfferDto
                    {
                        OfferId = offer.Id,
                        OrderId = order.Id,
                        OrderNumber = order.OrderNumber,
                        ServiceType = order.ServiceType,
                        Pickup = new PickupDto
                        {
                            Label = order.PickupLabel,
                            Location = new GooglePlaceLocationDto
                            {
                                Latitude = order.PickupLatitude,
                                Longitude = order.PickupLongitude
                            }
                        },
                        Destination = new PickupDto
                        {
                            Label = order.DestinationLabel,
                            Location = new GooglePlaceLocationDto
                            {
                                Latitude = order.DestinationLatitude,
                                Longitude = order.DestinationLongitude
                            }
                        },
                        PickupDistanceMeters = captain.DistanceMeters,
                        PickupEtaSeconds = captain.DurationSeconds,
                        TripDistanceMeters = order.EstimatedDistanceMeters,
                        TripDurationSeconds = order.EstimatedDurationSeconds,
                        Pricing = new PricingDto
                        {
                            FarePiastres = offer.PassengerOfferedFarePiastres,
                            EstimatedCaptainNetPiastres =
                                offer.PassengerOfferedFarePiastres -
                                (int)Math.Round(offer.PassengerOfferedFarePiastres * 0.15m, MidpointRounding.AwayFromZero),
                            CanCounter = false,
                            MinCounterFarePiastres = offer.PassengerOfferedFarePiastres * 80 / 100,
                            MaxCounterFarePiastres = offer.PassengerOfferedFarePiastres * 120 / 100
                        },
                        ExpiresAt = offer.ExpiresAt,
                        Details = new OfferDetailsDto
                        {
                            StoreName = storeDeliveryOrder.StoreNameSnapshot,
                            Items = storeDeliveryOrder.DeliveryItems
                                        .Select(item => new OfferDeliveryItemDto
                                        {
                                            Name = item.Name,
                                            Quantity = item.Quantity,
                                            Unit = item.Unit,
                                            Details = item.Details
                                        }).ToList(),

                            Source = storeDeliveryOrder.Source,
                            EstimatedItemsAmountPiastres = storeDeliveryOrder.ItemsSubtotalPiastres,
                            CustomerInstructions = storeDeliveryOrder.CustomerInstructions
                        }
                    };
                    await _orderHubNotificationService.SendNewOrderRequestAsync(offer.CaptainId, openOffer, cancellationToken);
                }
            }
            return order.Id;
        }
    }
}