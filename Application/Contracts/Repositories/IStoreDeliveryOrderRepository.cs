namespace Application.Contracts.Repositories
{
    public interface IStoreDeliveryOrderRepository
    {
        Task CreateStoreDeliveryOrderAsync(StoreDeliveryOrder storeDeliveryOrder, CancellationToken cancellationToken);
    }
}