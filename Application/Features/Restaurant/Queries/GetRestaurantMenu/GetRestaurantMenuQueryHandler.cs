using Application.Contracts.Repositories;
using Application.Features.Restaurant.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Restaurant.Queries.GetRestaurantMenu
{
    internal sealed class GetRestaurantMenuQueryHandler : IRequestHandler<GetRestaurantMenuQuery, OneOf<RestaurantMenuDto, Error>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStoreRepository _storeRepository;
        private readonly ICurrentUser _currentUser;
        public GetRestaurantMenuQueryHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            IStoreRepository storeRepository)
        {
            _storeRepository = storeRepository;
            _currentUser = currentUser;
            _userManager = userManager;
        }
        public async Task<OneOf<RestaurantMenuDto, Error>> Handle(GetRestaurantMenuQuery request, CancellationToken cancellationToken)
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

            var menu = await _storeRepository.GetRestaurantMenuAsync(request.RestaurantId, cancellationToken);
            if (menu is null)
                return StoreErrors.RestaurantMenuNotFound;
            return menu;
        }
    }
}