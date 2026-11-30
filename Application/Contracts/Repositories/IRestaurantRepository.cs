namespace Application.Contracts.Repositories
{
    public interface IRestaurantRepository
    {
        Task<Restaurant?> GetRestaurantByGooglePlaceIdAsync(string googlePlaceId, CancellationToken cancellationToken);
    }
}