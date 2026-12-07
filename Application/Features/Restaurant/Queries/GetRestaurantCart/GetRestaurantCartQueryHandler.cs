using Application.Contracts.Repositories;
using Application.Features.Restaurant.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Restaurant.Queries.GetRestaurantCart
{
    internal sealed class GetRestaurantCartQueryHandler : IRequestHandler<GetRestaurantCartQuery, OneOf<RestaurantCartDto, Error>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPassengerRepository _passengerRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly ICartRepository _cartRepository;
        private readonly ICurrentUser _currentUser;
        public GetRestaurantCartQueryHandler(IStoreRepository storeRepository, ICurrentUser currentUser, 
            UserManager<ApplicationUser> userManager, ICartRepository cartRepository, IPassengerRepository passengerRepository)
        {
            _passengerRepository = passengerRepository;
            _storeRepository = storeRepository;
            _cartRepository = cartRepository;
            _currentUser = currentUser;
            _userManager = userManager;
        }
        public async Task<OneOf<RestaurantCartDto, Error>> Handle(GetRestaurantCartQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            var restaurantExists = await _storeRepository.RestaurantExistsAsync(request.RestaurantId, cancellationToken);
            if (!restaurantExists)
                return StoreErrors.StoreNotFound;

            var passenger = await _passengerRepository.GetPassengerByUserIdAsync(userId, cancellationToken);
            if(passenger is null)
                return PassengerErrors.PassengerNotFound;

            return await _cartRepository.GetRestaurantCartAsync(passenger.Id, request.RestaurantId, cancellationToken);
        }
    }
}