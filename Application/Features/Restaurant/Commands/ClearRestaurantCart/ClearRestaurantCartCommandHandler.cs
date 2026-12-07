using Application.Contracts.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Restaurant.Commands.ClearRestaurantCart
{
    internal sealed class ClearRestaurantCartCommandHandler : IRequestHandler<ClearRestaurantCartCommand, OneOf<Unit, Error>>
    {
        private readonly IStoreRepository _storeRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPassengerRepository _passengerRepository;
        private readonly ICartRepository _cartRepository;
        private readonly ICurrentUser _currentUser;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IUnitOfWork _unitOfWork;
        public ClearRestaurantCartCommandHandler(IStoreRepository storeRepository, UserManager<ApplicationUser> userManager,
            IPassengerRepository passengerRepository, ICartRepository cartRepository, ICurrentUser currentUser,
            ICartItemRepository cartItemRepository, IUnitOfWork unitOfWork)
        {
            _storeRepository = storeRepository;
            _userManager = userManager;
            _passengerRepository = passengerRepository;
            _cartRepository = cartRepository;
            _currentUser = currentUser;
            _cartItemRepository = cartItemRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<OneOf<Unit, Error>> Handle(ClearRestaurantCartCommand request, CancellationToken cancellationToken)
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

            var restaurantExists = await _storeRepository.RestaurantExistsAsync(request.RestaurantId, cancellationToken);
            if (!restaurantExists)
                return StoreErrors.StoreNotFound;

            var cart = await _cartRepository.GetActiveCartByRestaurantIdAsync(request.RestaurantId, passenger.Id, cancellationToken);
            if (cart is null)
                return CartErrors.CartNotFoundOrEmpty;

            await _cartItemRepository.ClearCartItemsAsync(cart.Id, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);
            return Unit.Value;
        }
    }
}