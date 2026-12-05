namespace Application.Contracts.Repositories
{
    public interface IStoreRepository
    {
        Task<bool> StoreHasMenuAsync(string googlePlaceId, CancellationToken cancellationToken);
        Task<Store?> GetStoreByGoogleIdAsync(string googlePlaceId, CancellationToken cancellationToken);
    }
}