using Application.Features.Restaurant.Dtos;

namespace Application.Contracts.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetCartAsync(Guid passengerId, Guid storeId, CancellationToken cancellationToken);
        Task<Cart?> GetCartByGooglePlaceIdAsync(Guid passengerId, string placeId, CancellationToken cancellationToken);
        Task<RestaurantCartDto> GetRestaurantCartAsync(Guid passengerId, Guid restaurantId, CancellationToken cancellationToken);
        Task<Cart?> GetActiveCartByRestaurantIdAsync(Guid restaurantId, Guid passengerId, CancellationToken cancellationToken);
        Task CreateCartAsync(Cart cart, CancellationToken cancellationToken);
        Task<Guid> GetStoreIdByCartIdAsync(Guid cartId, CancellationToken cancellationToken);
    }
}