using Application.Features.Orders.Dtos;

namespace Application.Contracts.Repositories
{
    public interface IOrderRepository
    {
        Task CreateOrderAsync(Order order, CancellationToken cancellationToken);
        Task<Order?> GetOrderByIdAsync(Guid orderId, CancellationToken cancellationToken);
        Task<Order?> GetOrderByIdempotencyKeyAsync(Guid passengerId, string idempotencyKey, CancellationToken cancellationToken);
        Task<OrdersDto> GetOrdersAsync(Guid passengerId, Scope scope, int limit, CancellationToken cancellationToken);
        Task<bool> TryAcceptOrderAsync(Guid orderId, CancellationToken cancellationToken);
        Task<Order?> GetOrderForDispatchRetryAsync(Guid orderId, CancellationToken cancellationToken);
        Task<OrderDto?> GetOrderDetailsAsync(Guid orderId, CancellationToken cancellationToken);
        Task<Order?> GetOrderDetailsForCaptainAsync(Guid orderId, Guid captainId, CancellationToken cancellationToken);
        Task<Order?> GetOrderRouteForCaptainAsync(Guid orderId, Guid captainId, CancellationToken cancellationToken);
        Task<bool> IsPassengerOrderAsync(Guid orderId, Guid passengerId, CancellationToken cancellationToken);
        Task<bool> IsCaptainAssignedToOrderAsync(Guid orderId, Guid captainId, CancellationToken cancellationToken);
    }
}