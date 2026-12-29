namespace Application.Contracts.Repositories
{
    public interface IOrderDispatchAttemptRepository
    {
        Task CreateOrderDispatchAttemptAsync(OrderDispatchAttempt orderDispatchAttempt, CancellationToken cancellationToken);
        Task<bool> TryAssignedOrderDispatchAsync(Guid id, CancellationToken cancellationToken);
        Task<bool> TryExhaustOrderDispatchAsync(Guid id, CancellationToken cancellationToken);
        Task<bool> TryCancelOrderAndDispatchAsync(Guid id, CancellationToken cancellationToken);
        Task<OrderDispatchAttempt?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    }
}