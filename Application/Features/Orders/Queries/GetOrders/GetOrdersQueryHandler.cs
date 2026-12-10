using Application.Contracts.Repositories;
using Application.Features.Orders.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Orders.Queries.GetOrders
{
    internal sealed class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, OneOf<OrdersDto, Error>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPassengerRepository _passengerRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUser _currentUser;
        public GetOrdersQueryHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager
            , IOrderRepository orderRepository, IPassengerRepository passengerRepository)
        {
            _passengerRepository = passengerRepository;
            _orderRepository = orderRepository;
            _currentUser = currentUser;
            _userManager = userManager;
        }
        public async Task<OneOf<OrdersDto, Error>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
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

            return await _orderRepository.GetOrdersAsync(passenger.Id, request.Scope, request.Limit ?? 60, cancellationToken);
        }
    }
}