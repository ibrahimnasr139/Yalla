using Application.Contracts.Abstractions;
using Application.Contracts.ExternalServices.Google.Routes;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRoute;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;
using Application.Contracts.Repositories;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Orders.Commands.CreateStoreOrder
{
    internal sealed class CreateStoreOrderCommandHandler : IRequestHandler<CreateStoreOrderCommand, OneOf<Guid, Error>>
    {
        private readonly IStoreDeliveryOrderRepository _storeDeliveryOrderRepository;
        private readonly IOrderAttachmentRepository _orderAttachmentRepository;
        private readonly IOrderPaymentRepository _orderPaymentRepository;
        private readonly IDeliveryFeeCalculator _deliveryFeeCalculator;
        private readonly IFileUploadRepository _fileUploadRepository;
        private readonly IPassengerRepository _passengerRepository;
        private readonly IGoogleRoutesService _googleRoutesService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStoreRepository _storeRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ICartRepository _cartRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreateStoreOrderCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            IOrderRepository orderRepository, IStoreDeliveryOrderRepository storeDeliveryOrderRepository, IMapper mapper,
            IPassengerRepository passengerRepository, IOrderPaymentRepository orderPaymentRepository, IUnitOfWork unitOfWork,
            IStoreRepository storeRepository, IGoogleRoutesService googleRoutesService, IFileUploadRepository fileUploadRepository,
            IDeliveryFeeCalculator deliveryFeeCalculator, IOrderAttachmentRepository orderAttachmentRepository,
            ICartRepository cartRepository)
        {
            _storeDeliveryOrderRepository = storeDeliveryOrderRepository;
            _orderAttachmentRepository = orderAttachmentRepository;
            _orderPaymentRepository = orderPaymentRepository;
            _deliveryFeeCalculator = deliveryFeeCalculator;
            _fileUploadRepository = fileUploadRepository;
            _passengerRepository = passengerRepository;
            _googleRoutesService = googleRoutesService;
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
            {
                if (!string.IsNullOrWhiteSpace(request.StoreId))
                {
                    cart = await _cartRepository.GetCartByGooglePlaceIdAsync(passenger.Id, request.StoreId, cancellationToken);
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
                else
                {
                    //if (request.Items is null || request.Items.Count == 0)
                    //return CartErrors.CartNotFoundOrEmpty;
                    deliveryItems = _mapper.Map<List<DeliveryItem>>(request.Items);
                }
            }
            else
            {
                store = await _storeRepository.GetStoreByGoogleIdAsync(request.StoreId!, cancellationToken);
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

            //if (!string.IsNullOrWhiteSpace(request.StoreId))
            //{
            //    // Phase 1: Send StoreId And Items --> Store is not in DB
            //    if (!isMenuOrder)
            //    {
            //        cart = await _cartRepository.GetCartByGooglePlaceIdAsync(passenger.Id, request.StoreId, cancellationToken);
            //        if (cart is null || cart.CartItems.Count == 0)
            //            return CartErrors.CartNotFoundOrEmpty;

            //        if (cart.CartItems.Any(ci => !ci.MenuItem.IsActive || !ci.MenuItem.IsAvailable))
            //            return CartErrors.CartContainsUnavailableItems;

            //        deliveryItems = cart.CartItems.Select(ci => new DeliveryItem
            //        {
            //            Name = ci.MenuItem.Name,
            //            Details = ci.MenuItem.Description,
            //            Quantity = ci.Quantity,
            //            Notes = ci.Notes,
            //            MenuItemId = ci.MenuItemId,
            //            EstimatedUnitPricePiastres = ci.MenuItem.BasePricePiastres,
            //        }).ToList();
            //    }
            //    else
            //    {
            //        // Phase 2 : Send StoreId And Not Items --> Store in DB
            //        store = await _storeRepository.GetStoreByGoogleIdAsync(request.StoreId, cancellationToken);
            //        if (store is null)
            //            return StoreErrors.StoreNotFound;

            //        if (store.Category != request.StoreCategory)
            //            return StoreErrors.InvalidStoreCategory;

            //        cart = await _cartRepository.GetCartAsync(passenger.Id, store.Id, cancellationToken);
            //        if (cart is null || cart.CartItems.Count == 0)
            //            return CartErrors.CartNotFoundOrEmpty;

            //        if (cart.CartItems.Any(ci => !ci.MenuItem.IsActive || !ci.MenuItem.IsAvailable))
            //            return CartErrors.CartContainsUnavailableItems;

            //        deliveryItems = cart.CartItems.Select(ci => new DeliveryItem
            //        {
            //            Name = ci.MenuItem.Name,
            //            Details = ci.MenuItem.Description,
            //            Quantity = ci.Quantity,
            //            Notes = ci.Notes,
            //            MenuItemId = ci.MenuItemId,
            //            EstimatedUnitPricePiastres = ci.MenuItem.BasePricePiastres,
            //        }).ToList();
            //    }
            //}
            //// Phase 3 : dont Send StoreId And send Items -->  Store is not in DB
            //if (!isMenuOrder)
            //{
            //    if (request.Items is null || request.Items.Count == 0)
            //        return CartErrors.CartNotFoundOrEmpty;
            //    deliveryItems = _mapper.Map<List<DeliveryItem>>(request.Items);
            //}

            if (!(ValidLocationHelper.IsValidLocation(request.Pickup.Location.Latitude, request.Pickup.Location.Longitude)))
                return OrderErrors.InvalidPickupLocation;

            if (!ValidLocationHelper.IsValidLocation(request.Destination.Location.Latitude, request.Destination.Location.Longitude))
                return OrderErrors.InvalidDestinationLocation;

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

            var order = _mapper.Map<Order>(request);
            order.PassengerId = passenger.Id;

            var storeDeliveryOrder = _mapper.Map<StoreDeliveryOrder>(request);
            storeDeliveryOrder.OrderId = order.Id;
            storeDeliveryOrder.StoreId = store?.Id;
            storeDeliveryOrder.CartId = cart?.Id;
            storeDeliveryOrder.StoreNameSnapshot = store?.Name ?? request.Pickup.Label;
            storeDeliveryOrder.StorePhoneSnapshot = store?.Phone;
            storeDeliveryOrder.EstimatedDistanceMeters = routeData.DistanceMeters;
            storeDeliveryOrder.EstimatedDurationSeconds = durationSeconds;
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
            return order.Id;
        }
    }
}