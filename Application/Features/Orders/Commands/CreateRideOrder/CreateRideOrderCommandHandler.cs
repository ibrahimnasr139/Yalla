using Application.Contracts.Abstractions;
using Application.Contracts.BackgroundJobs;
using Application.Contracts.ExternalServices.Google.Routes;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRoute;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;
using Application.Contracts.Repositories;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Orders.Commands.CreateRideOrder
{
    internal sealed class CreateRideOrderCommandHandler : IRequestHandler<CreateRideOrderCommand, OneOf<Guid, Error>>
    {
        private readonly IOrderDispatchAttemptRepository _orderDispatchAttemptRepository;
        private readonly IRideOrderDispatchScheduler _rideOrderDispatchScheduler;
        private readonly IOrderPaymentRepository _orderPaymentRepository;
        private readonly IRideOrderRepository _rideOrderRepository;
        private readonly IPassengerRepository _passengerRepository;
        private readonly IGoogleRoutesService _googleRoutesService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IOrderRepository _orderRepository;
        private readonly IFareCalculator _fareCalculator;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreateRideOrderCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            IOrderRepository orderRepository, IRideOrderRepository rideOrderRepository, IUnitOfWork unitOfWork,
            IPassengerRepository passengerRepository, IOrderPaymentRepository orderPaymentRepository, IMapper mapper,
            IFareCalculator fareCalculator, IGoogleRoutesService googleRoutesService,
            IRideOrderDispatchScheduler rideOrderDispatchScheduler, IOrderDispatchAttemptRepository orderDispatchAttemptRepository)
        {
            _orderDispatchAttemptRepository = orderDispatchAttemptRepository;
            _rideOrderDispatchScheduler = rideOrderDispatchScheduler;
            _orderPaymentRepository = orderPaymentRepository;
            _rideOrderRepository = rideOrderRepository;
            _passengerRepository = passengerRepository;
            _googleRoutesService = googleRoutesService;
            _orderRepository = orderRepository;
            _fareCalculator = fareCalculator;
            _currentUser = currentUser;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<OneOf<Guid, Error>> Handle(CreateRideOrderCommand request, CancellationToken cancellationToken)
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

            if (request.ServiceType is not ServiceType.RIDE)
                return OrderErrors.InvalidServiceType;

            if (!RideOptionHelper.TryGetVehicleSelection(request.OptionId, out var selectedVehicleType, out _) ||
                selectedVehicleType != request.VehicleType)
                return OrderErrors.InvalidRideOption;

            if (!(ValidLocationHelper.IsValidLocation(request.Pickup.Location.Latitude, request.Pickup.Location.Longitude)))
                return OrderErrors.InvalidPickupLocation;

            if (!ValidLocationHelper.IsValidLocation(request.Destination.Location.Latitude, request.Destination.Location.Longitude))
                return OrderErrors.InvalidDestinationLocation;

            var existingOrder = await _orderRepository.GetOrderByIdempotencyKeyAsync(passenger.Id, request.IdempotencyKey, cancellationToken);
            if (existingOrder is not null)
                return OrderErrors.DuplicateOrder;

            var route = await _googleRoutesService.ComputeRouteAsync
            (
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

            if (!_fareCalculator.IsWithinDeliveryRange(routeData.DistanceMeters))
                return OrderErrors.DeliveryOutOfRange;

            var order = _mapper.Map<Order>(request);
            order.PassengerId = passenger.Id;
            order.EstimatedDistanceMeters = routeData.DistanceMeters;
            order.EstimatedDurationSeconds = durationSeconds;

            var rideOrder = _mapper.Map<RideOrder>(request);
            rideOrder.OrderId = order.Id;

            var orderPayment = new OrderPayment
            {
                OrderId = order.Id,
                AmountPiastres = request.PassengerOfferedFarePiastres,
                Method = PaymentMethod.CASH,
                Purpose = Purpose.RIDE_FARE
            };

            var orderDispatchAttempt = new OrderDispatchAttempt { OrderId = order.Id, };

            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                await _orderRepository.CreateOrderAsync(order, cancellationToken);
                await _rideOrderRepository.CreateRideOrderAsync(rideOrder, cancellationToken);
                await _orderPaymentRepository.CreateOrderPaymentAsync(orderPayment, cancellationToken);
                await _orderDispatchAttemptRepository.CreateOrderDispatchAttemptAsync(orderDispatchAttempt, cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
            _rideOrderDispatchScheduler.Schedule(order.Id, orderDispatchAttempt.Id, request.PassengerOfferedFarePiastres, request.OptionId, user.Gender);
            return order.Id;
        }
    }
}