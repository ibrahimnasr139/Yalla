namespace Application.Contracts.Repositories
{
    public interface IStoreRepository
    {
        Task<bool> RestaurantHasMenuAsync(string googlePlaceId, CancellationToken cancellationToken);
    }
}