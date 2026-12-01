namespace Infrastructure.Repositories
{
    public sealed class RestaurantRepository : IRestaurantRepository
    {
        private readonly AppDbContext _context;
        public RestaurantRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<bool> RestaurantHasMenuAsync(string googlePlaceId, CancellationToken cancellationToken)
        {
            return await _context.Restaurants
                .Include(r => r.Menu)
                .AnyAsync(r => r.GooglePlaceId == googlePlaceId && r.Menu != null && r.Menu.IsActive, cancellationToken);
        }
    }
}