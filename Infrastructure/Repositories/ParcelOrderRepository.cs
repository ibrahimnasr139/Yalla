namespace Infrastructure.Repositories
{
    internal sealed class ParcelOrderRepository : IParcelOrderRepository
    {
        private readonly AppDbContext _context;

        public ParcelOrderRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateParcelOrderAsync(ParcelOrder parcelOrder, CancellationToken cancellationToken)
        {
            await _context.ParcelOrders.AddAsync(parcelOrder, cancellationToken);
        }
    }
}