namespace Infrastructure.Repositories
{
    internal sealed class CartItemRepository : ICartItemRepository
    {
        private readonly AppDbContext _context;
        public CartItemRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateCartItemAsync(CartItem cartItem, CancellationToken cancellationToken)
        {
            await _context.CartItems.AddAsync(cartItem, cancellationToken);
        }
        public async Task UpdateCartItemAsync(CartItem cartItem, CancellationToken cancellationToken)
        {
            _context.CartItems.Update(cartItem);
            await Task.CompletedTask;
        }
        public async Task<List<CartItem>> GetCartItemsWithOptionsAsync(Guid cartId, Guid menuItemId, CancellationToken cancellationToken)
        {
            return await _context.CartItems
                .Include(ci => ci.CartItemOptions)
                .Where(ci => ci.CartId == cartId && ci.MenuItemId == menuItemId)
                .ToListAsync(cancellationToken);
        }
        public async Task ClearCartItemsAsync(Guid CartId, CancellationToken cancellationToken)
        {
            var cartItems = _context.CartItems.Where(ci => ci.CartId == CartId);
            _context.CartItems.RemoveRange(cartItems);
        }
        public async Task<CartItem?> GetCartItemByIdAsync(Guid cartItemId, CancellationToken cancellationToken)
        {
            return await _context.CartItems
                .Include(ci => ci.Cart)
                .Include(ci => ci.CartItemOptions)
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId, cancellationToken);
        }
        public async Task DeleteCartItemAsync(CartItem cartItem, CancellationToken cancellationToken)
        {
            _context.CartItems.Remove(cartItem);
            await Task.CompletedTask;
        }
    }
}