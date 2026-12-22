using Application.Features.Restaurant.Dtos;
using Domain.Enums;

namespace Infrastructure.Repositories
{
    internal sealed class CartRepository : ICartRepository
    {
        private readonly AppDbContext _context;
        public CartRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Cart?> GetCartAsync(Guid passengerId, Guid storeId, CancellationToken cancellationToken)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.MenuItem)
                .Where(c => c.PassengerId == passengerId && c.StoreId == storeId &&
                    c.Status == CartStatus.ACTIVE && (c.ExpiresAt == null || c.ExpiresAt > DateTime.UtcNow))
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<Cart?> GetCartByGooglePlaceIdAsync(Guid passengerId, string placeId, CancellationToken cancellationToken)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.MenuItem)
                .Where(c => c.PassengerId == passengerId && c.Store.GooglePlaceId == placeId &&
                    c.Status == CartStatus.ACTIVE && (c.ExpiresAt == null || c.ExpiresAt > DateTime.UtcNow))
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<RestaurantCartDto> GetRestaurantCartAsync(Guid passengerId, Guid restaurantId, CancellationToken cancellationToken)
        {
            var cart = await _context.Carts
                .AsNoTracking()
                .AsSplitQuery()
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.MenuItem)
                        .ThenInclude(mi => mi.ItemDiscounts)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.CartItemOptions)
                        .ThenInclude(cio => cio.MenuOption)
                            .ThenInclude(option => option.MenuOptionGroup)
                .Where(c => c.PassengerId == passengerId && c.StoreId == restaurantId &&
                    c.Status == CartStatus.ACTIVE && (c.ExpiresAt == null || c.ExpiresAt > DateTimeOffset.UtcNow.UtcDateTime))
                .FirstOrDefaultAsync(cancellationToken);

            if (cart is null || cart.CartItems.Count == 0)
                return new RestaurantCartDto { Cart = null };

            var offers = await _context.Offers
                .AsNoTracking()
                .Include(o => o.OfferItems)
                .Where(o => o.StoreId == restaurantId && o.IsActive &&
                    o.StartAt <= DateTimeOffset.UtcNow && (o.EndAt == null || o.EndAt > DateTimeOffset.UtcNow))
                .ToListAsync(cancellationToken);

            var cartItems = cart.CartItems.ToList();

            var itemPrices = cartItems.ToDictionary(ci => ci.Id,
                ci => Math.Max(0,
                    ci.MenuItem.BasePricePiastres +
                    ci.CartItemOptions.Sum(option => option.MenuOption.PriceDeltaPiastres))
            );

            var itemDiscounts = cartItems.ToDictionary(
                ci => ci.Id,
                ci =>
                {
                    var activeDiscount = ci.MenuItem.ItemDiscounts
                        .Where(discount => discount.IsActive && discount.StartAt <= DateTimeOffset.UtcNow &&
                            (discount.EndAt == null || discount.EndAt > DateTimeOffset.UtcNow))
                        .OrderByDescending(discount => discount.StartAt)
                        .FirstOrDefault();

                    return activeDiscount is null
                        ? 0
                        : CalculateDiscount(itemPrices[ci.Id], activeDiscount.DiscountType, activeDiscount.DiscountValue);
                }
            );

            var appliedOffers = new List<AppliedOfferDto>();

            foreach (var offer in offers)
            {
                var qualifyingItems = offer.OfferItems
                    .Where(x => x.Role == OfferItemRole.QUALIFYING)
                    .ToList();

                var rewardItems = offer.OfferItems
                    .Where(x => x.Role == OfferItemRole.REWARD)
                    .ToList();

                if (qualifyingItems.Count == 0)
                    continue;

                var qualifyingQuantities = qualifyingItems.ToDictionary(
                    x => x.Id,
                    x => cartItems
                        .Where(ci => ci.MenuItemId == x.MenuItemId)
                        .Sum(ci => ci.Quantity));

                if (qualifyingItems.Any(x =>
                    qualifyingQuantities[x.Id] < x.Quantity))
                    continue;

                var offerDiscount = 0;

                switch (offer.OfferType)
                {
                    case OfferType.PERCENTAGE:
                    case OfferType.FIXEDAMOUNT:
                        {
                            if (offer.DiscountType is null || offer.DiscountValue is null)
                                continue;

                            foreach (var qualifyingItem in qualifyingItems)
                            {
                                var matchingCartItems = cartItems
                                    .Where(ci => ci.MenuItemId == qualifyingItem.MenuItemId);

                                foreach (var cartItem in matchingCartItems)
                                {
                                    var unitPrice = itemPrices[cartItem.Id];

                                    var unitDiscount = CalculateDiscount(
                                        unitPrice,
                                        offer.DiscountType.Value,
                                        offer.DiscountValue.Value);

                                    var remainingUnitPrice = Math.Max(
                                        0,
                                        unitPrice - itemDiscounts[cartItem.Id]);

                                    unitDiscount = Math.Min(unitDiscount, remainingUnitPrice);

                                    var lineDiscount = unitDiscount * cartItem.Quantity;

                                    itemDiscounts[cartItem.Id] += unitDiscount;
                                    offerDiscount += lineDiscount;
                                }
                            }

                            break;
                        }

                    case OfferType.BUYONEGETONE:
                    case OfferType.BUYXGETY:
                        {
                            if (rewardItems.Count == 0)
                                continue;

                            var applicationCount = qualifyingItems
                                .Select(x => qualifyingQuantities[x.Id] / x.Quantity)
                                .Min();

                            foreach (var rewardItem in rewardItems)
                            {
                                if (rewardItem.RewardDiscountType is null ||
                                    rewardItem.RewardDiscountValue is null)
                                    continue;

                                var eligibleRewardQuantity =
                                    applicationCount * rewardItem.Quantity;

                                var remainingRewardQuantity = eligibleRewardQuantity;

                                var matchingCartItems = cartItems
                                    .Where(ci => ci.MenuItemId == rewardItem.MenuItemId)
                                    .ToList();

                                foreach (var cartItem in matchingCartItems)
                                {
                                    if (remainingRewardQuantity <= 0)
                                        break;

                                    var discountedQuantity = Math.Min(cartItem.Quantity, remainingRewardQuantity);

                                    var unitPrice = itemPrices[cartItem.Id];

                                    var unitDiscount = CalculateDiscount(
                                        unitPrice, (DiscountType)rewardItem.RewardDiscountType.Value,
                                        rewardItem.RewardDiscountValue.Value);

                                    var remainingUnitPrice = Math.Max(0, unitPrice - itemDiscounts[cartItem.Id]);

                                    unitDiscount = Math.Min(unitDiscount, remainingUnitPrice);

                                    var lineDiscount = unitDiscount * discountedQuantity;

                                    itemDiscounts[cartItem.Id] += unitDiscount;
                                    offerDiscount += lineDiscount;

                                    remainingRewardQuantity -= discountedQuantity;
                                }
                            }

                            break;
                        }
                }

                if (offerDiscount > 0)
                {
                    appliedOffers.Add(new AppliedOfferDto
                    {
                        OfferId = offer.Id,
                        Name = offer.Name,
                        DiscountPiastres = offerDiscount
                    });
                }
            }

            var items = cartItems.Select(cartItem =>
            {
                var menuItem = cartItem.MenuItem;

                var unitPrice = itemPrices[cartItem.Id];
                var unitDiscount = itemDiscounts[cartItem.Id];

                var lineSubtotal = cartItem.Quantity * unitPrice;
                var lineDiscount = cartItem.Quantity * unitDiscount;
                var lineTotal = lineSubtotal - lineDiscount;

                var issue = !menuItem.IsActive || !menuItem.IsAvailable
                    ? "ITEM_UNAVAILABLE"
                    : null;

                return new CartItemDto
                {
                    Id = cartItem.Id,
                    MenuItemId = cartItem.MenuItemId,
                    Name = menuItem.Name,
                    ImageUrl = menuItem.ImageUrl,
                    Options = cartItem.CartItemOptions.Select(option => new CartOptionDto
                    {
                        MenuOptionId = option.MenuOptionId,
                        GroupName = option.MenuOption.MenuOptionGroup.Name,
                        Name = option.MenuOption.Name,
                        PriceDeltaPiastres = option.MenuOption.PriceDeltaPiastres
                    }).ToList(),
                    Quantity = cartItem.Quantity,
                    Notes = cartItem.Notes,
                    UnitPricePiastres = unitPrice,
                    LineSubtotalPiastres = lineSubtotal,
                    LineDiscountPiastres = lineDiscount,
                    LineTotalPiastres = lineTotal,
                    Issue = issue
                };
            }).ToList();

            var cartDto = new CartDto
            {
                Id = cart.Id,
                RestaurantId = cart.StoreId,
                Items = items,
                AppliedOffers = appliedOffers,
                ItemsSubtotalPiastres = items.Sum(item => item.LineSubtotalPiastres),
                DiscountTotalPiastres = items.Sum(item => item.LineDiscountPiastres),
                ItemsTotalPiastres = items.Sum(item => item.LineTotalPiastres),
                CanCheckout = items.All(item => item.Issue is null),
                UpdatedAt = cart.UpdatedAt
            };

            return new RestaurantCartDto { Cart = cartDto };
        }
        public async Task<Cart?> GetActiveCartByRestaurantIdAsync(Guid restaurantId, Guid passengerId, CancellationToken cancellationToken)
        {
            return await _context.Carts.FirstOrDefaultAsync(c => c.StoreId == restaurantId && c.PassengerId == passengerId && c.Status == CartStatus.ACTIVE, cancellationToken);
        }
        public async Task CreateCartAsync(Cart cart, CancellationToken cancellationToken)
        {
            await _context.Carts.AddAsync(cart, cancellationToken);
        }
        public async Task<Guid> GetStoreIdByCartIdAsync(Guid cartId, CancellationToken cancellationToken)
        {
            return await _context.Carts.Where(c => c.Id == cartId)
                .Select(c => c.StoreId).FirstOrDefaultAsync(cancellationToken);
        }

        private static int CalculateDiscount(int basePricePiastres, DiscountType discountType, decimal discountValue)
        {
            return discountType switch
            {
                DiscountType.PERCENTAGE => (int)(basePricePiastres * discountValue / 100m),
                DiscountType.FIXEDAMOUNT => (int)Math.Min(basePricePiastres, discountValue),
                _ => 0
            };
        }
    }
}