using Application.Contracts.Abstractions;
using Application.Contracts.ExternalServices.Google.Routes;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRoute;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;
using Application.Contracts.Repositories;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;
using System.Globalization;

namespace Application.Features.Orders.Commands.CreateStoreOrder
{
    internal sealed class CreateStoreOrderCommandHandler : IRequestHandler<CreateStoreOrderCommand, OneOf<string, Error>>
    {
        private readonly ICurrentUser _currentUser;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IOrderRepository _orderRepository;
        private readonly IStoreDeliveryOrderRepository _storeDeliveryOrderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPassengerRepository _passengerRepository;
        private readonly IOrderPaymentRepository _orderPaymentRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly IMapper _mapper;
        private readonly IGoogleRoutesService _googleRoutesService;
        private readonly IDeliveryFeeCalculator _deliveryFeeCalculator;
        private readonly IOrderAttachmentRepository _orderAttachmentRepository;
        private readonly IFileUploadRepository _fileUploadRepository;

        public CreateStoreOrderCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            IOrderRepository orderRepository, IStoreDeliveryOrderRepository storeDeliveryOrderRepository, IUnitOfWork unitOfWork,
            IPassengerRepository passengerRepository, IOrderPaymentRepository orderPaymentRepository,
            IStoreRepository storeRepository, IMapper mapper, IGoogleRoutesService googleRoutesService,
            IDeliveryFeeCalculator deliveryFeeCalculator, IOrderAttachmentRepository orderAttachmentRepository,
            IFileUploadRepository fileUploadRepository)
        {
            _currentUser = currentUser;
            _userManager = userManager;
            _orderRepository = orderRepository;
            _storeDeliveryOrderRepository = storeDeliveryOrderRepository;
            _unitOfWork = unitOfWork;
            _passengerRepository = passengerRepository;
            _orderPaymentRepository = orderPaymentRepository;
            _storeRepository = storeRepository;
            _mapper = mapper;
            _googleRoutesService = googleRoutesService;
            _deliveryFeeCalculator = deliveryFeeCalculator;
            _orderAttachmentRepository = orderAttachmentRepository;
            _fileUploadRepository = fileUploadRepository;
        }
        public async Task<OneOf<string, Error>> Handle(CreateStoreOrderCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            if (request.ServiceType is not ServiceType.STORE)
                return OrderErrors.InvalidServiceType;

            var passenger = await _passengerRepository.GetPassengerByUserIdAsync(userId, cancellationToken);
            if (passenger is null)
                return PassengerErrors.PassengerNotFound;

            var existingOrder = await _orderRepository.GetOrderByIdempotencyKeyAsync(passenger.Id, request.IdempotencyKey, cancellationToken);
            if (existingOrder is not null)
                return OrderErrors.DuplicateOrder;

            var store = await _storeRepository.GetStoreByGoogleIdAsync(request.StoreId, cancellationToken);
            if (store is null)
                return StoreErrors.StoreNotFound;

            if (!(ValidLocationHelper.IsValidLocation(request.Pickup.Latitude, request.Pickup.Longitude)))
                return OrderErrors.InvalidPickupLocation;

            if (!ValidLocationHelper.IsValidLocation(request.Destination.Location.Latitude, request.Destination.Location.Longitude))
                return OrderErrors.InvalidDestinationLocation;

            var attachmentIds = request.AttachmentFileIds.Distinct().ToList();
            if (attachmentIds.Count != request.AttachmentFileIds.Count)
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
                    Origin = new RouteLocation(store.Latitude, store.Longitude),
                    Destination = new RouteLocation(request.Destination.Location.Latitude, request.Destination.Location.Longitude)
                },
                cancellationToken
            );
            var routeData = route.Routes.FirstOrDefault();
            if (routeData is null)
                return OrderErrors.RouteNotFound;

            if (!TryParseGoogleDuration(routeData.Duration, out var durationSeconds))
                return OrderErrors.InvalidRouteDuration;

            if (!_deliveryFeeCalculator.IsWithinDeliveryRange(routeData.DistanceMeters))
                return OrderErrors.DeliveryOutOfRange;

            var order = _mapper.Map<Order>(request);
            order.PassengerId = passenger.Id;

            var storeDeliveryOrder = _mapper.Map<StoreDeliveryOrder>(request);
            storeDeliveryOrder.OrderId = order.Id;
            storeDeliveryOrder.StoreId = store.Id;
            storeDeliveryOrder.StoreNameSnapshot = store.Name;
            storeDeliveryOrder.StorePhoneSnapshot = store.Phone;
            storeDeliveryOrder.EstimatedDistanceMeters = routeData.DistanceMeters;
            storeDeliveryOrder.EstimatedDurationSeconds = durationSeconds;

            var orderPayments = request.Payments.Select(payment => new OrderPayment
            {
                Purpose = payment.Purpose,
                Method = payment.Method,
                OrderId = order.Id
            }).ToList();

            var attachments = request.AttachmentFileIds.Select(fileId => new OrderAttachment
            {
                Purpose = Purpose.SERVICE_FEE,
                OrderId = order.Id,
                FileId = fileId
            }).ToList();

            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                await _orderRepository.CreateOrderAsync(order, cancellationToken);
                await _storeDeliveryOrderRepository.CreateStoreDeliveryOrderAsync(storeDeliveryOrder, cancellationToken);
                await _orderPaymentRepository.CreateOrderPaymentsAsync(orderPayments, cancellationToken);
                await _orderAttachmentRepository.CreateOrderAttachmentsAsync(attachments, cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
            return ResponseConstants.StoreDeliveryOrderCreated;
        }
        private static bool TryParseGoogleDuration(string duration, out int seconds)
        {
            seconds = 0;
            if (string.IsNullOrWhiteSpace(duration) || !duration.EndsWith('s'))
                return false;

            var numericPart = duration[..^1];

            if (!double.TryParse(numericPart, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
                return false;

            if (value < 0 || value > int.MaxValue)
                return false;

            seconds = (int)Math.Ceiling(value);
            return true;
        }
    }
}