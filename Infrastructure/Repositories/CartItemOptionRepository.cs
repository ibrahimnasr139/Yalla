namespace Infrastructure.Repositories
{
    internal sealed class CartItemOptionRepository : ICartItemOptionRepository
    {
        private readonly AppDbContext _context;
        public CartItemOptionRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateCartItemOptionsAsync(IEnumerable<CartItemOption> cartItemOptions, CancellationToken cancellationToken)
        {
            await _context.CartItemOptions.AddRangeAsync(cartItemOptions, cancellationToken);
        }
        public async Task RemoveCartItemOptionsAsync(IEnumerable<CartItemOption> cartItemOptions, CancellationToken cancellationToken)
        {
            _context.CartItemOptions.RemoveRange(cartItemOptions);
            await Task.CompletedTask;
        }
    }
}