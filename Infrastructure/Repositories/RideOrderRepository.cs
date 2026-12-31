namespace Infrastructure.Repositories
{
    internal sealed class RideOrderRepository : IRideOrderRepository
    {
        private readonly AppDbContext _context;
        public RideOrderRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateRideOrderAsync(RideOrder rideOrder, CancellationToken cancellationToken)
        {
            await _context.RideOrders.AddAsync(rideOrder, cancellationToken);
        }
    }
}