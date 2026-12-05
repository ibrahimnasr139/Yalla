namespace Infrastructure.Repositories
{
    internal sealed class StoreDeliveryOrderRepository : IStoreDeliveryOrderRepository
    {
        private readonly AppDbContext _context;
        public StoreDeliveryOrderRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateStoreDeliveryOrderAsync(StoreDeliveryOrder storeDeliveryOrder, CancellationToken cancellationToken)
        {
            await _context.StoreDeliveryOrders.AddAsync(storeDeliveryOrder, cancellationToken);
        }
    }
}