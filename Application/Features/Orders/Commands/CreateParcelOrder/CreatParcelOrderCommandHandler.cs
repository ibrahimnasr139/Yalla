using Application.Contracts.Abstractions;
using Application.Contracts.BackgroundJobs;
using Application.Contracts.ExternalServices.Google.Routes;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRoute;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;
using Application.Contracts.Repositories;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Orders.Commands.CreateParcelOrder
{
    internal sealed class CreatParcelOrderCommandHandler : IRequestHandler<CreatParcelOrderCommand, OneOf<Guid, Error>>
    {
        private readonly IOrderDispatchAttemptRepository _orderDispatchAttemptRepository;
        private readonly IOrderPaymentRepository _orderPaymentRepository;
        private readonly IOrderDispatchScheduler _orderDispatchScheduler;
        private readonly IParcelOrderRepository _parcelOrderRepository;
        private readonly IDeliveryFeeCalculator _deliveryFeeCalculator;
        private readonly IPassengerRepository _passengerRepository;
        private readonly IGoogleRoutesService _googleRoutesService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreatParcelOrderCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            IOrderRepository orderRepository, IParcelOrderRepository parcelOrderRepository, IUnitOfWork unitOfWork,
            IPassengerRepository passengerRepository, IOrderPaymentRepository orderPaymentRepository, IMapper mapper,
            IDeliveryFeeCalculator deliveryFeeCalculator, IGoogleRoutesService googleRoutesService,
            IOrderDispatchScheduler orderDispatchScheduler, IOrderDispatchAttemptRepository orderDispatchAttemptRepository)
        {
            _orderDispatchAttemptRepository = orderDispatchAttemptRepository;
            _orderDispatchScheduler = orderDispatchScheduler;
            _orderPaymentRepository = orderPaymentRepository;
            _parcelOrderRepository = parcelOrderRepository;
            _deliveryFeeCalculator = deliveryFeeCalculator;
            _passengerRepository = passengerRepository;
            _googleRoutesService = googleRoutesService;
            _orderRepository = orderRepository;
            _currentUser = currentUser;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<OneOf<Guid, Error>> Handle(CreatParcelOrderCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            var passenger = await _passengerRepository.GetPassengerByUserIdAsync(userId, cancellationToken);
            if (passenger is null)
                return PassengerErrors.PassengerNotFound;

            if (request.ServiceType is not ServiceType.PARCEL)
                return OrderErrors.InvalidServiceType;

            if (!(ValidLocationHelper.IsValidLocation(request.Pickup.Location.Latitude, request.Pickup.Location.Longitude)))
                return OrderErrors.InvalidPickupLocation;

            if (!ValidLocationHelper.IsValidLocation(request.Destination.Location.Latitude, request.Destination.Location.Longitude))
                return OrderErrors.InvalidDestinationLocation;

            var existingOrder = await _orderRepository.GetOrderByIdempotencyKeyAsync(passenger.Id, request.IdempotencyKey, cancellationToken);
            if (existingOrder is not null)
                return OrderErrors.DuplicateOrder;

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

            var deliveryFeePiastres = _deliveryFeeCalculator.Calculate(routeData.DistanceMeters);

            var order = _mapper.Map<Order>(request);
            order.PassengerId = passenger.Id;
            order.EstimatedDistanceMeters = routeData.DistanceMeters;
            order.EstimatedDurationSeconds = durationSeconds;

            var parcelOrder = _mapper.Map<ParcelOrder>(request);
            parcelOrder.OrderId = order.Id;

            var orderPayments = request.Payments.Select(payment => new OrderPayment
            {
                Purpose = payment.Purpose,
                Method = payment.Method,
                AmountPiastres = deliveryFeePiastres,
                OrderId = order.Id
            }).ToList();

            var orderDispatchAttempt = new OrderDispatchAttempt { OrderId = order.Id, };

            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                await _orderRepository.CreateOrderAsync(order, cancellationToken);
                await _parcelOrderRepository.CreateParcelOrderAsync(parcelOrder, cancellationToken);
                await _orderPaymentRepository.CreateOrderPaymentsAsync(orderPayments, cancellationToken);
                await _orderDispatchAttemptRepository.CreateOrderDispatchAttemptAsync(orderDispatchAttempt, cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }

            _orderDispatchScheduler.Schedule(order.Id, orderDispatchAttempt.Id, deliveryFeePiastres);
            return order.Id;
        }
    }
}