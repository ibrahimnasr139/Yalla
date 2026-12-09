using Application.Features.Restaurant.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace Infrastructure.Repositories
{
    public sealed class StoreRepository : IStoreRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public StoreRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<RestaurantMenuDto?> GetRestaurantMenuAsync(Guid restaurantId, CancellationToken cancellationToken)
        {
            return await _context.Stores
                .AsNoTracking()
                .Where(store => store.Id == restaurantId && store.IsActive && store.Menu != null && store.Menu.IsActive)
                .ProjectTo<RestaurantMenuDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<Store?> GetStoreByGoogleIdAsync(string googlePlaceId, CancellationToken cancellationToken)
        {
            return await _context.Stores.AsNoTracking().FirstOrDefaultAsync(s => s.GooglePlaceId == googlePlaceId && s.IsActive, cancellationToken);
        }
        public async Task<Store?> GetStoreByIdAsync(Guid storeId, CancellationToken cancellationToken)
        {
            return await _context.Stores.AsNoTracking().FirstOrDefaultAsync(s => s.Id == storeId && s.IsActive, cancellationToken);
        }
        public Task<bool> RestaurantExistsByGoogleIdAsync(string restaurantId, CancellationToken cancellationToken)
        {
            return _context.Stores.AnyAsync(r => r.GooglePlaceId == restaurantId && r.IsActive, cancellationToken);
        }
        public Task<bool> RestaurantExistsAsync(Guid restaurantId, CancellationToken cancellationToken)
        {
            return _context.Stores.AnyAsync(r => r.Id == restaurantId && r.IsActive, cancellationToken);
        }
        public async Task<bool> StoreHasMenuAsync(string googlePlaceId, CancellationToken cancellationToken)
        {
            return await _context.Stores
                .Include(r => r.Menu)
                .AnyAsync(r => r.GooglePlaceId == googlePlaceId && r.Menu != null && r.Menu.IsActive, cancellationToken);
        }
    }
}