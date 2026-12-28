using Application.Contracts.Repositories;
using Application.Features.Orders.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Orders.Commands.AcceptOrder
{
    internal sealed class AcceptOrderCommandHandler : IRequestHandler<AcceptOrderCommand, OneOf<AcceptOrderDto, Error>>
    {
        private readonly IOrderDispatchAttemptRepository _orderDispatchAttemptRepository;
        private readonly IOrderCaptainOfferRepository _orderCaptainOfferRepository;
        private readonly IOrderAssignmentRepository _orderAssignmentRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICaptainRepository _captainRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        public AcceptOrderCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            IOrderAssignmentRepository orderAssignmentRepository, IOrderRepository orderRepository,
            ICaptainRepository captainRepository, IOrderCaptainOfferRepository orderCaptainOfferRepository,
            IUnitOfWork unitOfWork, IOrderDispatchAttemptRepository orderDispatchAttemptRepository)
        {
            _orderDispatchAttemptRepository = orderDispatchAttemptRepository;
            _orderCaptainOfferRepository = orderCaptainOfferRepository;
            _orderAssignmentRepository = orderAssignmentRepository;
            _captainRepository = captainRepository;
            _orderRepository = orderRepository;
            _userManager = userManager;
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
        }
        public async Task<OneOf<AcceptOrderDto, Error>> Handle(AcceptOrderCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            var order = await _orderRepository.GetOrderByIdAsync(request.OrderId, cancellationToken);
            if (order is null)
                return OrderErrors.OrderNotFound;

            if (order.Status is not OrderStatus.SEARCHING)
                return OrderErrors.OrderNotSearching;

            var captain = await _captainRepository.GetCaptainByUserIdAsync(userId, cancellationToken);
            if (captain is null)
                return CaptainErrors.CaptainNotFound;

            if (!captain.IsVerified)
                return CaptainErrors.CaptainNotVerified;

            if (captain.AvailabilityStatus is not AvailabilityStatus.ONLINE)
                return CaptainErrors.CaptainNotOnline;

            if (captain.Vehicle is null)
                return CpatainVehicleErrors.VehicleNotFound;

            if (captain.Vehicle.VerificationStatus is not VerificationStatus.VERIFIED)
                return CpatainVehicleErrors.CaptainVehicleNotVerified;

            var hasActiveAssignment = await _orderAssignmentRepository.CaptainHasActiveAssignmentAsync(captain.Id, cancellationToken);
            if (hasActiveAssignment)
                return CaptainErrors.CaptainHasActiveAssignment;

            var captainOffer = await _orderCaptainOfferRepository.GetCaptainOfferByOrderIdAsync(captain.Id, request.OrderId, cancellationToken);
            if (captainOffer is null)
                return OrderErrors.OfferNotAvailable;

            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var isAccepted = await _orderRepository.TryAcceptOrderAsync(request.OrderId, cancellationToken);
                if (!isAccepted)
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return OrderErrors.OrderAlreadyAccepted;
                }
                var isOfferAccepted = await _orderCaptainOfferRepository.TryAcceptOfferAsync(captainOffer.Id, captain.Id, order.Id, cancellationToken);
                if (!isOfferAccepted)
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return OrderErrors.OfferNotAvailable;
                }
                var isAssigned = await _orderDispatchAttemptRepository.TryAssignedOrderDispatchAsync(captainOffer.OrderDispatchAttemptId, cancellationToken);
                if (!isAssigned)
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return OrderErrors.OrderAlreadyAssigned;
                }

                await _orderCaptainOfferRepository.CancelOtherOffersAsync(request.OrderId, captainOffer.Id, cancellationToken);

                var newOrderAssignment = new OrderAssignment
                {
                    CaptainId = captain.Id,
                    OrderId = request.OrderId,
                    AcceptedOfferId = captainOffer.Id,
                };
                await _orderAssignmentRepository.CreateOrderAssignmentAsync(newOrderAssignment, cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
            return new AcceptOrderDto { OrderId = request.OrderId };
        }
    }
}