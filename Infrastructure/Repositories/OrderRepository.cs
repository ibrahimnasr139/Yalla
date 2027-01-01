using Application.Contracts.Abstractions;
using Application.Features.Orders.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Enums;

namespace Infrastructure.Repositories
{
    internal sealed class OrderRepository : IOrderRepository
    {
        private readonly IFareCalculator _fareCalculator;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public OrderRepository(AppDbContext context, IFareCalculator fareCalculator, IMapper mapper)
        {
            _fareCalculator = fareCalculator;
            _mapper = mapper;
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
        public async Task<OrderDto?> GetOrderDetailsAsync(Guid orderId, CancellationToken cancellationToken)
        {
            var order = await _context.Orders
                .Where(o => o.Id == orderId)
                .ProjectTo<OrderDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);

            if (order is null)
                return null;

            var fareData = await _context.Orders
                .Where(o => o.Id == orderId)
                .Select(o => new OrderFareData
                {
                    ServiceType = o.ServiceType,
                    EstimatedDistanceMeters = o.EstimatedDistanceMeters,
                    AgreedFarePiastres = o.RideOrder != null ? (int?)o.RideOrder.AgreedFarePiastres : null,
                    PassengerOfferedFarePiastres = o.RideOrder != null ? (int?)o.RideOrder.PassengerOfferedFarePiastres : null
                }).FirstAsync(cancellationToken);

            var fareLines = BuildFareLines(fareData);

            order.Fare = new FareDto
            {
                Lines = fareLines,
                TotalPiastres = fareLines.Sum(line => line.Kind == Kind.CHARGE.ToString().ToLowerInvariant() ? line.AmountPiastres : -line.AmountPiastres)
            };
            return order;
        }
        public async Task<Order?> GetOrderRouteForCaptainAsync(Guid orderId, Guid captainId, CancellationToken cancellationToken)
        {
            return await _context.Orders
                .AsNoTracking()
                .FirstOrDefaultAsync(order => order.Id == orderId && order.OrderAssignments.Any(assignment => assignment.CaptainId == captainId), cancellationToken);
        }
        public async Task<bool> IsPassengerOrderAsync(Guid orderId, Guid passengerId, CancellationToken cancellationToken)
        {
            return await _context.Orders
                .AnyAsync(order => order.Id == orderId && order.PassengerId == passengerId, cancellationToken);
        }
        public async Task<bool> IsCaptainAssignedToOrderAsync(Guid orderId, Guid captainId, CancellationToken cancellationToken)
        {
            return await _context.Orders.AnyAsync(order => order.Id == orderId && order.OrderAssignments.Any(assignment => assignment.CaptainId == captainId), cancellationToken);
        }
        public async Task<Order?> GetOrderDetailsForCaptainAsync(Guid orderId, Guid captainId, CancellationToken cancellationToken)
        {
            return await _context.Orders
                .AsNoTracking()
                .Where(order => order.Id == orderId && order.OrderAssignments.Any(assignment => assignment.CaptainId == captainId))
                .Include(order => order.Passenger)
                    .ThenInclude(passenger => passenger.User)
                .Include(order => order.ParcelOrder)
                .Include(order => order.StoreDeliveryOrder)
                    .ThenInclude(storeOrder => storeOrder!.DeliveryItems)
                .Include(order => order.StoreDeliveryOrder)
                    .ThenInclude(storeOrder => storeOrder!.DeliveryReceipts)
                .Include(order => order.RideOrder)
                .Include(order => order.OrderFinancial)
                .Include(order => order.OrderRating)
                .Include(order => order.Payments)
                .Include(order => order.OrderAssignments.Where(assignment => assignment.CaptainId == captainId))
                    .ThenInclude(assignment => assignment.AcceptedOffer)
                .AsSplitQuery()
                .FirstOrDefaultAsync(cancellationToken);
        }

        private List<LineDto> BuildFareLines(OrderFareData order)
        {
            return order.ServiceType switch
            {
                ServiceType.RIDE =>
                [
                    new LineDto
                    {
                        Label = "حق المشوار",
                        AmountPiastres = order.AgreedFarePiastres?? order.PassengerOfferedFarePiastres?? 0,                        Kind = Kind.CHARGE.ToString().ToLowerInvariant()
                    }
                ],
                ServiceType.PARCEL or ServiceType.STORE_DELIVERY =>
                [
                    new LineDto
                    {
                        Label = "حق التوصيل",
                        AmountPiastres = _fareCalculator.CalculateDeliveryFare(order.EstimatedDistanceMeters),
                        Kind = Kind.CHARGE.ToString().ToLowerInvariant()
                    }
                ],
                _ => throw new InvalidOperationException($"Cannot build fare for service type {order.ServiceType}.")
            };
        }
        private sealed class OrderFareData
        {
            public ServiceType ServiceType { get; init; }
            public int EstimatedDistanceMeters { get; init; }
            public int? AgreedFarePiastres { get; init; }
            public int? PassengerOfferedFarePiastres { get; init; }
        }
    }
}