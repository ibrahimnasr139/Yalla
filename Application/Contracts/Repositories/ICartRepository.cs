using Application.Features.Restaurant.Dtos;

namespace Application.Contracts.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetCartAsync(Guid passengerId, Guid storeId, CancellationToken cancellationToken);
        Task<RestaurantCartDto> GetRestaurantCartAsync(Guid passengerId, Guid restaurantId, CancellationToken cancellationToken);
    }
}