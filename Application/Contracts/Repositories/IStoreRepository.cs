using Application.Features.Restaurant.Dtos;

namespace Application.Contracts.Repositories
{
    public interface IStoreRepository
    {
        Task<Store?> GetStoreByGoogleIdAsync(string googlePlaceId, CancellationToken cancellationToken);
        Task<RestaurantMenuDto?> GetRestaurantMenuAsync(Guid restaurantId, CancellationToken cancellationToken);
        Task<bool> StoreHasMenuAsync(string googlePlaceId, CancellationToken cancellationToken);
        Task<bool> RestaurantExistsByGoogleIdAsync(string googlePlaceId, CancellationToken cancellationToken);
        Task<bool> RestaurantExistsAsync(Guid restaurantId, CancellationToken cancellationToken);
        Task<Store?> GetStoreByIdAsync(Guid storeId, CancellationToken cancellationToken);
    }
}