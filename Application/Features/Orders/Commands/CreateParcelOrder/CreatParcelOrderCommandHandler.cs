using Application.Contracts.Repositories;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Orders.Commands.CreateParcelOrder
{
    internal sealed class CreatParcelOrderCommandHandler : IRequestHandler<CreatParcelOrderCommand, OneOf<string, Error>>
    {
        private readonly IParcelOrderRepository _parcelOrderRepository;
        private readonly IOrderPaymentRepository _orderPaymentRepository;
        private readonly IPassengerRepository _passengerRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreatParcelOrderCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            IOrderRepository orderRepository, IParcelOrderRepository parcelOrderRepository, IUnitOfWork unitOfWork,
            IPassengerRepository passengerRepository, IOrderPaymentRepository orderPaymentRepository, IMapper mapper)
        {
            _orderPaymentRepository = orderPaymentRepository;
            _parcelOrderRepository = parcelOrderRepository;
            _passengerRepository = passengerRepository;
            _orderRepository = orderRepository;
            _currentUser = currentUser;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<OneOf<string, Error>> Handle(CreatParcelOrderCommand request, CancellationToken cancellationToken)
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

            var order = _mapper.Map<Order>(request);
            order.PassengerId = passenger.Id;

            var parcelOrder = _mapper.Map<ParcelOrder>(request);
            parcelOrder.OrderId = order.Id;

            var orderPayments = request.Payments.Select(payment => new OrderPayment
            {
                Purpose = payment.Purpose,
                Method = payment.Method,
                OrderId = order.Id
            }).ToList();

            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                await _orderRepository.CreateOrderAsync(order, cancellationToken);
                await _parcelOrderRepository.CreateParcelOrderAsync(parcelOrder, cancellationToken);
                await _orderPaymentRepository.CreateOrderPaymentsAsync(orderPayments, cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
            return ResponseConstants.ParcelOrderCreated;
        }
    }
}