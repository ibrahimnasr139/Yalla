using Application.Features.Orders.Dtos;
using Domain.Enums;

namespace Infrastructure.Repositories
{
    internal sealed class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;
        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateOrderAsync(Order order, CancellationToken cancellationToken)
        {
            await _context.Orders.AddAsync(order, cancellationToken);
        }
        public async Task<Order?> GetOrderByIdAsync(Guid orderId, CancellationToken cancellationToken)
        {
            return await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
        }
        public async Task<Order?> GetOrderByIdempotencyKeyAsync(Guid passengerId, string idempotencyKey, CancellationToken cancellationToken)
        {
            return await _context.Orders.FirstOrDefaultAsync(o => o.PassengerId == passengerId && o.IdempotencyKey == idempotencyKey, cancellationToken);
        }
        public async Task<OrdersDto> GetOrdersAsync(Guid passengerId, Scope scope, int limit, CancellationToken cancellationToken)
        {
            var query = _context.Orders.Where(o => o.PassengerId == passengerId).AsQueryable();
            if (scope == Scope.ACTIVE)
                query = query.Where(o => o.Status == OrderStatus.SEARCHING || o.Status == OrderStatus.ACCEPTED ||
                o.Status == OrderStatus.IN_PROGRESS);
            else if (scope == Scope.PAST)
                query = query.Where(o => o.Status == OrderStatus.COMPLETED || o.Status == OrderStatus.CANCELLED ||
                o.Status == OrderStatus.ARRIVED || o.Status == OrderStatus.EXPIRED);

            var orders = await query
                .OrderByDescending(o => o.CreatedAt)
                .Take(limit)
                .ToListAsync(cancellationToken);

            return new OrdersDto
            {
                Items = orders.Select(o => new OrderItemDto
                {
                    Id = o.Id,
                    ServiceType = o.ServiceType,
                    Status = o.Status,
                    Title = o.ServiceType switch
                    {
                        ServiceType.PARCEL => o.ParcelOrder!.ReceiverName,
                        ServiceType.STORE_DELIVERY => o.StoreDeliveryOrder?.StoreNameSnapshot ?? "Unknown",
                        ServiceType.RIDE => o.DestinationLabel ?? "Unknown",
                        _ => "Unknown"
                    },
                    Subtitle = o.ServiceType switch
                    {
                        ServiceType.PARCEL => o.PickupLabel,
                        ServiceType.STORE_DELIVERY => $"{o.StoreDeliveryOrder?.DeliveryItems.Count ?? 0} items",
                        ServiceType.RIDE => o.PickupLabel ?? "Unknown",
                        _ => "Unknown"
                    },
                    TotalPiastres = o.Payments.Sum(p => p.AmountPiastres),
                    CreatedAt = o.CreatedAt,
                }).ToList()
            };
        }
        public async Task<bool> TryAcceptOrderAsync(Guid orderId, CancellationToken cancellationToken)
        {
            var affectedRows = await _context.Orders
                .Where(x => x.Id == orderId && x.Status == OrderStatus.SEARCHING)
                .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Status, OrderStatus.ACCEPTED), cancellationToken);

            return affectedRows == 1;
        }
        public async Task<Order?> GetOrderForDispatchRetryAsync(Guid orderId, CancellationToken cancellationToken)
        {
            return await _context.Orders
                .Include(x => x.ParcelOrder)
                .Include(x => x.StoreDeliveryOrder)
                .Include(x => x.RideOrder)
                .FirstOrDefaultAsync(x => x.Id == orderId, cancellationToken);
        }
    }
}