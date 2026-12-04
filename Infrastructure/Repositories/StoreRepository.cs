namespace Infrastructure.Repositories
{
    public sealed class StoreRepository : IStoreRepository
    {
        private readonly AppDbContext _context;
        public StoreRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<bool> RestaurantHasMenuAsync(string googlePlaceId, CancellationToken cancellationToken)
        {
            return await _context.Stores
                .Include(r => r.Menu)
                .AnyAsync(r => r.GooglePlaceId == googlePlaceId && r.Menu != null && r.Menu.IsActive, cancellationToken);
        }
    }
}