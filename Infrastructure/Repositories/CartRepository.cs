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
    }
}