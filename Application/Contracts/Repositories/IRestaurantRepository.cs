namespace Application.Contracts.Repositories
{
    public interface IRestaurantRepository
    {
        Task<bool> RestaurantHasMenuAsync(string googlePlaceId, CancellationToken cancellationToken);
    }
}