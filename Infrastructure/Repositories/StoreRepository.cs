namespace Infrastructure.Repositories
{
    public sealed class StoreRepository : IStoreRepository
    {
        private readonly AppDbContext _context;
        public StoreRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Store?> GetStoreByGoogleIdAsync(string googlePlaceId, CancellationToken cancellationToken)
        {
            return await _context.Stores.AsNoTracking().FirstOrDefaultAsync(s => s.GooglePlaceId == googlePlaceId && s.IsActive, cancellationToken);
        }
        public async Task<bool> StoreHasMenuAsync(string googlePlaceId, CancellationToken cancellationToken)
        {
            return await _context.Stores
                .Include(r => r.Menu)
                .AnyAsync(r => r.GooglePlaceId == googlePlaceId && r.Menu != null && r.Menu.IsActive, cancellationToken);
        }
    }
}