using Application.Contracts.BackgroundJobs;
using Application.Contracts.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Orders.Commands.RejectOrder
{
    internal sealed class RejectOrderCommandHandler : IRequestHandler<RejectOrderCommand, OneOf<string, Error>>
    {
        private readonly IOrderCaptainOfferRepository _orderCaptainOfferRepository;
        private readonly IDispatchRetryScheduler _dispatchRetryScheduler;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICaptainRepository _captainRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUser _currentUser;
        public RejectOrderCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            IOrderRepository orderRepository, ICaptainRepository captainRepository,
            IOrderCaptainOfferRepository orderCaptainOfferRepository, IDispatchRetryScheduler dispatchRetryScheduler)
        {
            _orderCaptainOfferRepository = orderCaptainOfferRepository;
            _dispatchRetryScheduler = dispatchRetryScheduler;
            _captainRepository = captainRepository;
            _orderRepository = orderRepository;
            _userManager = userManager;
            _currentUser = currentUser;
        }
        public async Task<OneOf<string, Error>> Handle(RejectOrderCommand request, CancellationToken cancellationToken)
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

            var captainOffer = await _orderCaptainOfferRepository.GetCaptainOfferByOrderIdAsync(captain.Id, request.OrderId, cancellationToken);
            if (captainOffer is null)
                return OrderErrors.OfferNotAvailable;

            var isRejected = await _orderCaptainOfferRepository.TryRejectOfferAsync(captainOffer.Id, captain.Id, request.OrderId, cancellationToken);
            if (!isRejected)
                return OrderErrors.OfferNotAvailable;

            _dispatchRetryScheduler.Schedule(captainOffer.OrderDispatchAttemptId, captainOffer.PassengerOfferedFarePiastres);
            return ResponseConstants.OrderRejected;
        }
    }
}