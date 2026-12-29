using Application.Contracts.Abstractions;
using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;
using Application.Features.Captains.Dtos;
using Application.Features.Orders.Dtos;
using Domain.Enums;

namespace Infrastructure.Repositories
{
    internal sealed class OrderRepository : IOrderRepository
    {
        private readonly IDeliveryFeeCalculator _deliveryFeeCalculator;
        private readonly AppDbContext _context;
        public OrderRepository(AppDbContext context, IDeliveryFeeCalculator deliveryFeeCalculator)
        {
            _deliveryFeeCalculator = deliveryFeeCalculator;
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
                .Include(o => o.ParcelOrder)
                .Include(o => o.StoreDeliveryOrder)
                .Include(o => o.RideOrder)
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

            if (order == null)
                return null;

            var fareLines = BuildFareLines(order);

            return new OrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                ServiceType = order.ServiceType,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                Title = order.ServiceType switch
                {
                    ServiceType.PARCEL => "توصيل طلبيه",
                    ServiceType.STORE_DELIVERY => "توصيل اوردر",
                    ServiceType.RIDE => "مشوار",
                    _ => "غير معرف"
                },
                Store = order.StoreDeliveryOrder?.StoreNameSnapshot,
                Pickup = new PickupDto
                {
                    Label = order.PickupLabel,
                    Location = new GooglePlaceLocationDto
                    {
                        Latitude = order.PickupLatitude,
                        Longitude = order.PickupLongitude
                    }
                },
                Destination = new PickupDto
                {
                    Label = order.DestinationLabel,
                    Location = new GooglePlaceLocationDto
                    {
                        Latitude = order.DestinationLatitude,
                        Longitude = order.DestinationLongitude
                    }
                },
                Items = order.StoreDeliveryOrder?.DeliveryItems.Select(item => new DeliveryItemDto
                {
                    Name = item.Name,
                    Unit = item.Unit,
                    Quantity = item.Quantity,
                }).ToList(),
                DeliveryReceipt = order.StoreDeliveryOrder?.DeliveryReceipts.Select(receipt => new DeliveryReceiptDto
                {
                    Id = receipt.Id,
                    FileUploadId = receipt.FileUploadId,
                    AmountPiastres = receipt.AmountPiastres,
                    Url = receipt.FileUpload.Url,
                    PurchasedAt = receipt.PurchasedAt,
                    UploadedAt = receipt.FileUpload.CreatedAt
                }).FirstOrDefault(),
                Captain = order.OrderAssignments
                    .Select(oa => new CaptainDto
                    {
                        Id = oa.CaptainId,
                        Name = $"{oa.Captain.User.FirstName} {oa.Captain.User.LastName}",
                        Plate = oa.Captain.Vehicle.PlateNumber!,
                        Vehicle = oa.Captain.Vehicle.Model
                    }).FirstOrDefault(),
                CancelReason = order.CancelReason,
                Fare = new FareDto
                {
                    Lines = fareLines,
                    TotalPiastres = fareLines.Sum(line => line.Kind == Kind.CHARGE.ToString().ToLowerInvariant()
                        ? line.AmountPiastres
                        : -line.AmountPiastres)
                },
                Payments = order.Payments.Select(p => new OrderPaymentDto
                {
                    AmountPiastres = p.AmountPiastres,
                    Method = p.Method,
                    Purpose = p.Purpose,
                    Status = p.Status
                }).ToList(),
                MyRating = order.OrderRating.Stars,
                CanRate = order.Status == OrderStatus.COMPLETED,
                CanReorder = order.Status == OrderStatus.COMPLETED
            };
        }
        private List<LineDto> BuildFareLines(Order order)
        {
            return order.ServiceType switch
            {
                ServiceType.RIDE when order.RideOrder is not null =>
                [
                    new LineDto
                    {
                        Label = "حق المشوار",
                        AmountPiastres = order.RideOrder.AgreedFarePiastres
                            ?? order.RideOrder.PassengerOfferedFarePiastres,
                        Kind = Kind.CHARGE.ToString().ToLowerInvariant()
                    }
                ],

                ServiceType.PARCEL or ServiceType.STORE_DELIVERY =>
                [
                    new LineDto
                    {
                        Label = "حق التوصيل",
                        AmountPiastres = _deliveryFeeCalculator.Calculate(order.EstimatedDistanceMeters),
                        Kind = Kind.CHARGE.ToString().ToLowerInvariant()
                    }
                ],
                _ => throw new InvalidOperationException($"Cannot build fare for order {order.Id} with service type {order.ServiceType}.")
            };
        }
    }
}