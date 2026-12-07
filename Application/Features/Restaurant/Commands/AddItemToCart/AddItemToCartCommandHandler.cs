using Application.Contracts.Repositories;
using Application.Features.Restaurant.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Restaurant.Commands.AddItemToCart
{
    internal sealed class AddItemToCartCommandHandler : IRequestHandler<AddItemToCartCommand, OneOf<RestaurantCartDto, Error>>
    {
        private readonly ICartItemOptionRepository _cartItemOptionRepository;
        private readonly IMenuOptionRepository _menuOptionRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPassengerRepository _passengerRepository;
        private readonly IMenuItemRepository _menuItemRepository;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly ICartRepository _cartRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        public AddItemToCartCommandHandler(UserManager<ApplicationUser> userManager, ICurrentUser currentUser,
            IStoreRepository storeRepository, IPassengerRepository passengerRepository, IMenuItemRepository menuItemRepository,
            ICartRepository cartRepository, ICartItemRepository cartItemRepository, ICartItemOptionRepository cartItemOptionRepository,
            IMenuOptionRepository menuOptionRepository, IUnitOfWork unitOfWork)
        {
            _cartItemOptionRepository = cartItemOptionRepository;
            _menuOptionRepository = menuOptionRepository;
            _passengerRepository = passengerRepository;
            _cartItemRepository = cartItemRepository;
            _menuItemRepository = menuItemRepository;
            _storeRepository = storeRepository;
            _cartRepository = cartRepository;
            _userManager = userManager;
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
        }
        public async Task<OneOf<RestaurantCartDto, Error>> Handle(AddItemToCartCommand request, CancellationToken cancellationToken)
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

            if (request.Quantity < 1 && request.Quantity > 20)
                return MenuOptionErrors.InvalidMenuOptions;

            var restaurantExists = await _storeRepository.RestaurantExistsAsync(request.RestaurantId, cancellationToken);
            if (!restaurantExists)
                return StoreErrors.StoreNotFound;

            var menuItem = await _menuItemRepository.GetMenuItemAsync(request.MenuItemId, cancellationToken);
            if (menuItem is null || !menuItem.IsActive || !menuItem.IsAvailable)
                return MenuItemErrors.ItemUnavailable;

            if (menuItem.MenuCategory.Menu.StoreId != request.RestaurantId)
                return MenuItemErrors.ItemNotFound;

            var selectedOptionIds = request.MenuOptionIds ?? new List<Guid>();
            var validationError = await ValidateOptionsAsync(menuItem, selectedOptionIds, cancellationToken);
            if (validationError is not null)
                return validationError;

            var passengerCart = await _cartRepository.GetActiveCartByRestaurantIdAsync(request.RestaurantId, passenger.Id, cancellationToken);
            if (passengerCart is null)
            {
                passengerCart = new Cart
                {
                    StoreId = request.RestaurantId,
                    PassengerId = passenger.Id,
                };
                await _cartRepository.CreateCartAsync(passengerCart, cancellationToken);
            }

            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var existingCartItem = await FindExistingCartItemAsync(passengerCart.Id, request.MenuItemId, selectedOptionIds, cancellationToken);
                if (existingCartItem is not null)
                {
                    var newQuantity = existingCartItem.Quantity + request.Quantity;
                    if (newQuantity > 20)
                    {
                        await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                        return MenuOptionErrors.InvalidMenuOptions;
                    }

                    existingCartItem.Quantity = newQuantity;
                    if (!string.IsNullOrEmpty(request.Notes))
                        existingCartItem.Notes = request.Notes;
                    await _cartItemRepository.UpdateCartItemAsync(existingCartItem, cancellationToken);
                }
                else
                {
                    var cartItem = new CartItem
                    {
                        Quantity = request.Quantity,
                        Notes = request.Notes,
                        CartId = passengerCart.Id,
                        MenuItemId = request.MenuItemId
                    };
                    await _cartItemRepository.CreateCartItemAsync(cartItem, cancellationToken);

                    if (selectedOptionIds.Count > 0)
                    {
                        var cartItemOptions = new List<CartItemOption>();
                        foreach (var optionId in selectedOptionIds)
                        {
                            cartItemOptions.Add(new CartItemOption
                            {
                                CartItemId = cartItem.Id,
                                MenuOptionId = optionId
                            });
                        }
                        await _cartItemOptionRepository.CreateCartItemOptionsAsync(cartItemOptions, cancellationToken);
                    }
                }
                await _unitOfWork.CommitTransactionAsync(cancellationToken);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
            return await _cartRepository.GetRestaurantCartAsync(passenger.Id, request.RestaurantId, cancellationToken);
        }
        private async Task<CartItem?> FindExistingCartItemAsync(Guid cartId, Guid menuItemId, List<Guid> optionIds, CancellationToken cancellationToken)
        {
            var cartItems = await _cartItemRepository.GetCartItemsWithOptionsAsync(cartId, menuItemId, cancellationToken);
            foreach (var cartItem in cartItems)
            {
                var existingOptionIds = cartItem.CartItemOptions.Select(cio => cio.MenuOptionId).OrderBy(id => id).ToList();
                var selectedOptionIds = optionIds.OrderBy(id => id).ToList();

                if (existingOptionIds.SequenceEqual(selectedOptionIds))
                    return cartItem;
            }
            return null;
        }
        private async Task<Error?> ValidateOptionsAsync(MenuItem menuItem, List<Guid> selectedOptionIds, CancellationToken cancellationToken)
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