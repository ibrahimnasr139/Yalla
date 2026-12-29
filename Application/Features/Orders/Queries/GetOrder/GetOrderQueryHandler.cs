using Application.Contracts.Repositories;
using Application.Features.Orders.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Orders.Queries.GetOrder
{
    internal sealed class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, OneOf<OrderDto, Error>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPassengerRepository _passengerRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUser _currentUser;
        public GetOrderQueryHandler(IOrderRepository orderRepository, IPassengerRepository passengerRepository,
            ICurrentUser currentUser, UserManager<ApplicationUser> userManager)
        {
            _passengerRepository = passengerRepository;
            _orderRepository = orderRepository;
            _userManager = userManager;
            _currentUser = currentUser;
        }
        public async Task<OneOf<OrderDto, Error>> Handle(GetOrderQuery request, CancellationToken cancellationToken)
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

            var result = await _orderRepository.GetOrderDetailsAsync(request.OrderId, cancellationToken);
            if (result is null)
                return OrderErrors.OrderNotFound;
            return result;
        }
    }
}