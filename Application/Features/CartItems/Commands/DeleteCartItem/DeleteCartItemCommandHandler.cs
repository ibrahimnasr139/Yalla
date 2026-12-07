using Application.Contracts.Repositories;
using Application.Features.Restaurant.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.CartItems.Commands.DeleteCartItem
{
    internal sealed class DeleteCartItemCommandHandler : IRequestHandler<DeleteCartItemCommand, OneOf<RestaurantCartDto, Error>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPassengerRepository _passengerRepository;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly ICartRepository _cartRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        public DeleteCartItemCommandHandler(UserManager<ApplicationUser> userManager, ICurrentUser currentUser,
            ICartItemRepository cartItemRepository, IPassengerRepository passengerRepository, IUnitOfWork unitOfWork,
            ICartRepository cartRepository)
        {
            _cartItemRepository = cartItemRepository;
            _passengerRepository = passengerRepository;
            _cartRepository = cartRepository;
            _currentUser = currentUser;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
        }
        public async Task<OneOf<RestaurantCartDto, Error>> Handle(DeleteCartItemCommand request, CancellationToken cancellationToken)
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

            var cartItem = await _cartItemRepository.GetCartItemByIdAsync(request.CartItemId, cancellationToken);
            if (cartItem is null)
                return CartItemErrors.CartItemNotFound;

            if (cartItem.Cart.PassengerId != passenger.Id)
                return CartErrors.CartNotFoundOrEmpty;

            if (cartItem.Cart.Status != CartStatus.ACTIVE)
                return CartErrors.CartNotFoundOrEmpty;

            await _cartItemRepository.DeleteCartItemAsync(cartItem, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);

            var restaurantId = await _cartRepository.GetStoreIdByCartIdAsync(cartItem.CartId, cancellationToken);
            return await _cartRepository.GetRestaurantCartAsync(passenger.Id, restaurantId, cancellationToken);

        }
    }
}