using Application.Constants;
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
        public async Task<bool> TryCancelOrderAndDispatchAsync(Guid id, CancellationToken cancellationToken)
        {
            var orderId = await _context.OrderDispatchAttempts
                .Where(x => x.Id == id)
                .Select(x => x.OrderId)
                .FirstOrDefaultAsync(cancellationToken);
            if (orderId == Guid.Empty)
                return false;

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            var now = DateTime.UtcNow;

            var affectedAttempts = await _context.OrderDispatchAttempts
                .Where(x => x.Id == id && x.Status == DispatchAttemptStatus.SEARCHING && x.Order.Status == OrderStatus.SEARCHING &&
                    !x.Offers.Any(o => o.Status == CaptainOfferStatus.WAITING || o.Status == CaptainOfferStatus.ACCEPTED))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Status, DispatchAttemptStatus.CANCELLED)
                    .SetProperty(x => x.CompletedAt, now)
                    .SetProperty(x => x.UpdatedAt, now), cancellationToken);

            if (affectedAttempts != 1)
                return false;

            var affectedOrders = await _context.Orders
                .Where(x => x.Id == orderId && x.Status == OrderStatus.SEARCHING)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Status, OrderStatus.CANCELLED)
                    .SetProperty(x => x.CancelledAt, now)
                    .SetProperty(x => x.CancelledByType, CancelledByType.SYSTEM)
                    .SetProperty(x => x.CancelReasonCode, CancelReasonCode.OTHER)
                    .SetProperty(x => x.CancelReason, ResponseConstants.CaptainsNotAvailableNow)
                    .SetProperty(x => x.UpdatedAt, now), cancellationToken);

            if (affectedOrders != 1)
                return false;

            await transaction.CommitAsync(cancellationToken);
            return true;
        }
    }
}
