using Domain.Enums;

namespace Infrastructure.Repositories
{
    internal sealed class OrderDispatchAttemptRepository : IOrderDispatchAttemptRepository
    {
        private readonly AppDbContext _context;
        public OrderDispatchAttemptRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<OrderDispatchAttempt?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.OrderDispatchAttempts.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }
        public async Task CreateOrderDispatchAttemptAsync(OrderDispatchAttempt orderDispatchAttempt, CancellationToken cancellationToken)
        {
            await _context.OrderDispatchAttempts.AddAsync(orderDispatchAttempt, cancellationToken);
        }
        public async Task<bool> TryAssignedOrderDispatchAsync(Guid id, CancellationToken cancellationToken)
        {
            var affectedRows = await _context.OrderDispatchAttempts
               .Where(x => x.Id == id && x.Status == DispatchAttemptStatus.SEARCHING)
               .ExecuteUpdateAsync(setters => setters
                   .SetProperty(x => x.Status, DispatchAttemptStatus.ASSIGNED)
                   .SetProperty(x => x.CompletedAt, DateTime.UtcNow)
                   .SetProperty(x => x.UpdatedAt, DateTime.UtcNow), cancellationToken);
            return affectedRows == 1;
        }
        public async Task<bool> TryExhaustOrderDispatchAsync(Guid id, CancellationToken cancellationToken)
        {
            var affectedRows = await _context.OrderDispatchAttempts
                .Where(x => x.Id == id && x.Status == DispatchAttemptStatus.SEARCHING && x.Order.Status == OrderStatus.SEARCHING &&
                    !x.Offers.Any(o => o.Status == CaptainOfferStatus.WAITING || o.Status == CaptainOfferStatus.ACCEPTED))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Status, DispatchAttemptStatus.EXHAUSTED)
                    .SetProperty(x => x.CompletedAt, DateTime.UtcNow)
                    .SetProperty(x => x.UpdatedAt, DateTime.UtcNow), cancellationToken);

            return affectedRows == 1;
        }
        public async Task<bool> TryCancelOrderDispatchAsync(Guid id, CancellationToken cancellationToken)
        {
            var affectedRows = await _context.OrderDispatchAttempts
                .Where(x => x.Id == id && x.Status == DispatchAttemptStatus.SEARCHING && x.Order.Status == OrderStatus.SEARCHING &&
                    !x.Offers.Any(o => o.Status == CaptainOfferStatus.WAITING || o.Status == CaptainOfferStatus.ACCEPTED))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Status, DispatchAttemptStatus.CANCELLED)
                    .SetProperty(x => x.CompletedAt, DateTime.UtcNow)
                    .SetProperty(x => x.UpdatedAt, DateTime.UtcNow), cancellationToken);

            return affectedRows == 1;
        }
    }
}
