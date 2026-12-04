namespace Application.Contracts.Repositories
{
    public interface IOrderRepository
    {
        Task CreateOrderAsync(Order order, CancellationToken cancellationToken);
        Task<Order?> GetOrderByIdAsync(Guid orderId, CancellationToken cancellationToken);
        Task<Order?> GetOrderByIdempotencyKeyAsync(Guid passengerId, string idempotencyKey, CancellationToken cancellationToken);
    }
}