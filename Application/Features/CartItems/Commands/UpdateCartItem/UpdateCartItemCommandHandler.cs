using Application.Contracts.Repositories;
using Application.Features.Restaurant.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.CartItems.Commands.UpdateCartItem
{
    internal sealed class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand, OneOf<RestaurantCartDto, Error>>
    {
        private readonly ICartItemOptionRepository _cartItemOptionRepository;
        private readonly IMenuOptionRepository _menuOptionRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPassengerRepository _passengerRepository;
        private readonly IMenuItemRepository _menuItemRepository;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly ICartRepository _cartRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        public UpdateCartItemCommandHandler(UserManager<ApplicationUser> userManager, ICurrentUser currentUser,
            IPassengerRepository passengerRepository, IMenuItemRepository menuItemRepository, IUnitOfWork unitOfWork,
            ICartRepository cartRepository, ICartItemRepository cartItemRepository, ICartItemOptionRepository cartItemOptionRepository,
            IMenuOptionRepository menuOptionRepository)
        {
            _cartItemOptionRepository = cartItemOptionRepository;
            _menuOptionRepository = menuOptionRepository;
            _passengerRepository = passengerRepository;
            _cartItemRepository = cartItemRepository;
            _menuItemRepository = menuItemRepository;
            _cartRepository = cartRepository;
            _userManager = userManager;
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
        }
        public async Task<OneOf<RestaurantCartDto, Error>> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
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

            if (request.Quantity.HasValue)
            {
                if (request.Quantity.Value < 1 || request.Quantity.Value > 20)
                    return CartItemErrors.InvalidQuantity;
                cartItem.Quantity = request.Quantity.Value;
            }

            if (request.Notes is not null)
                cartItem.Notes = request.Notes;

            if (request.MenuOptionIds is not null)
            {
                var menuItem = await _menuItemRepository.GetMenuItemAsync(cartItem.MenuItemId, cancellationToken);
                if (menuItem is null)
                    return MenuItemErrors.ItemUnavailable;

                var validationError = await ValidateOptionsAsync(menuItem, request.MenuOptionIds, cancellationToken);
                if (validationError is not null)
                    return validationError;

                var existingOptions = cartItem.CartItemOptions.ToList();
                await _cartItemOptionRepository.RemoveCartItemOptionsAsync(existingOptions, cancellationToken);

                var newOptions = request.MenuOptionIds.Select(optionId => new CartItemOption
                {
                    CartItemId = cartItem.Id,
                    MenuOptionId = optionId
                }).ToList();

                if (newOptions.Count > 0)
                    await _cartItemOptionRepository.CreateCartItemOptionsAsync(newOptions, cancellationToken);
            }
            await _unitOfWork.SaveAsync(cancellationToken);
            var restaurantId = await _cartRepository.GetStoreIdByCartIdAsync(cartItem.CartId, cancellationToken);
            return await _cartRepository.GetRestaurantCartAsync(passenger.Id, restaurantId, cancellationToken);
        }
        private async Task<Error?> ValidateOptionsAsync(Domain.Entities.MenuItem menuItem, List<Guid> selectedOptionIds, CancellationToken cancellationToken)
        {
            var optionGroups = menuItem.MenuOptionGroups.ToList();
            foreach (var group in optionGroups.Where(g => g.IsRequired))
            {
                var selectedFromGroup = selectedOptionIds.Where(id => group.MenuOptions.Any(opt => opt.Id == id)).ToList();
                if (selectedFromGroup.Count == 0)
                    return MenuOptionErrors.InvalidMenuOptions;

                if (selectedFromGroup.Count < group.MinSelect || selectedFromGroup.Count > group.MaxSelect)
                    return MenuOptionErrors.InvalidMenuOptions;
            }
            foreach (var optionId in selectedOptionIds)
            {
                var option = await _menuOptionRepository.GetMenuOptionAsync(optionId, cancellationToken);
                if (option is null || !option.IsAvailable)
                    return MenuOptionErrors.InvalidMenuOptions;

                if (!menuItem.MenuOptionGroups.Any(og => og.MenuOptions.Any(opt => opt.Id == optionId)))
                    return MenuOptionErrors.InvalidMenuOptions;
            }
            return null;
        }
    }
}