namespace Infrastructure.Repositories
{
    public sealed class RestaurantRepository : IRestaurantRepository
    {
        private readonly AppDbContext _context;

        public RestaurantRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Restaurant?> GetRestaurantByGooglePlaceIdAsync(string googlePlaceId, CancellationToken cancellationToken)
        {
            return await _context.Restaurants
                .AsNoTracking()
                .Include(r => r.Menu)
                .FirstOrDefaultAsync(r => r.GooglePlaceId == googlePlaceId && r.IsActive, cancellationToken);
        }
    }
}