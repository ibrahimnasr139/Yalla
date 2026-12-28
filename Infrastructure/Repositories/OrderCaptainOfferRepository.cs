using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;
using Application.Features.Captains.Dtos;
using Application.Features.Orders.Dtos;
using Domain.Enums;

namespace Infrastructure.Repositories
{
    internal sealed class OrderCaptainOfferRepository : IOrderCaptainOfferRepository
    {
        private readonly AppDbContext _context;
        public OrderCaptainOfferRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateOrderCaptainOffersAsync(IEnumerable<OrderCaptainOffer> offers, CancellationToken cancellationToken)
        {
            await _context.OrderCaptainOffers.AddRangeAsync(offers, cancellationToken);
        }
        public async Task<bool> CaptainHasOrderOffer(Guid captainId, CancellationToken cancellationToken)
        {
            return await _context.OrderCaptainOffers
                .AnyAsync(o => o.CaptainId == captainId && o.Status == CaptainOfferStatus.WAITING, cancellationToken);
        }
        public async Task<List<OpenOfferDto>> GetOpenOffersByCaptainIdAsync(Guid captainId, CancellationToken cancellationToken)
        {
            var openOffers = await _context.OrderCaptainOffers
                .Where(o => o.CaptainId == captainId && o.Status == CaptainOfferStatus.WAITING && o.ExpiresAt > DateTime.UtcNow)
                .Select(o => new OpenOfferDto
                {
                    OfferId = o.Id,
                    OrderId = o.OrderId,
                    OrderNumber = o.Order.OrderNumber,
                    ServiceType = o.Order.ServiceType.ToString().ToUpperInvariant(),
                    Pickup = new PickupDto
                    {
                        Label = o.Order.PickupLabel,
                        Location = new GooglePlaceLocationDto
                        {
                            Latitude = o.Order.PickupLatitude,
                            Longitude = o.Order.PickupLongitude
                        }
                    },
                    Destination = new PickupDto
                    {
                        Label = o.Order.DestinationLabel,
                        Location = new GooglePlaceLocationDto
                        {
                            Latitude = o.Order.DestinationLatitude,
                            Longitude = o.Order.DestinationLongitude
                        }
                    },

                    TripDistanceMeters = o.Order.EstimatedDistanceMeters,
                    TripDurationSeconds = o.Order.EstimatedDurationSeconds,
                    Pricing = new PricingDto
                    {
                        FarePiastres = o.PassengerOfferedFarePiastres,
                        EstimatedCaptainNetPiastres = o.PassengerOfferedFarePiastres - (int)Math.Round(o.PassengerOfferedFarePiastres * 0.15m, MidpointRounding.AwayFromZero),
                        CanCounter = o.Order.ServiceType == ServiceType.RIDE,
                        MinCounterFarePiastres = o.PassengerOfferedFarePiastres * 80 / 100,
                        MaxCounterFarePiastres = o.PassengerOfferedFarePiastres * 120 / 100
                    },
                    ExpiresAt = o.ExpiresAt,
                    Details = o.Order.ServiceType == ServiceType.RIDE
                        ? new OfferDetailsDto
                        {
                            VehicleType = o.Captain.Vehicle!.Type,
                            PassengerNote = o.Order.RideOrder!.PassengerNote
                        }
                        : o.Order.ServiceType == ServiceType.PARCEL
                            ? new OfferDetailsDto
                            {
                                PackageType = o.Order.ParcelOrder!.PackageType,
                                PackageSize = o.Order.ParcelOrder!.PackageSize,
                                Description = o.Order.ParcelOrder!.PackageDescription,
                                Quantity = o.Order.ParcelOrder!.Quantity,
                                IsFragile = o.Order.ParcelOrder!.IsFragile,
                                DeclaredValuePiastres = o.Order.ParcelOrder!.DeclaredValuePiastres,
                                PaidBy = o.Order.ParcelOrder!.PaidBy,
                                DeliveryNotes = o.Order.ParcelOrder!.DeliveryNotes
                            }
                            : o.Order.ServiceType == ServiceType.STORE_DELIVERY
                                ? new OfferDetailsDto
                                {
                                    StoreName = o.Order.StoreDeliveryOrder!.StoreNameSnapshot,
                                    Items = o.Order.StoreDeliveryOrder.DeliveryItems
                                        .Select(item => new OfferDeliveryItemDto
                                        {
                                            Name = item.Name,
                                            Quantity = item.Quantity,
                                            Unit = item.Unit,
                                            Details = item.Details
                                        }).ToList(),

                                    Source = o.Order.StoreDeliveryOrder!.Source.ToString().ToUpperInvariant(),
                                    EstimatedItemsAmountPiastres = o.Order.StoreDeliveryOrder!.ItemsSubtotalPiastres,
                                    CustomerInstructions = o.Order.StoreDeliveryOrder.CustomerInstructions
                                }
                                : null!
                }).ToListAsync(cancellationToken);
            return openOffers;
        }
        public async Task<OrderCaptainOffer?> GetCaptainOfferByOrderIdAsync(Guid captainId, Guid orderId, CancellationToken cancellationToken)
        {
            return await _context.OrderCaptainOffers
                .FirstOrDefaultAsync(oco => oco.CaptainId == captainId && oco.OrderId == orderId &&
                    oco.Status == CaptainOfferStatus.WAITING && oco.ExpiresAt > DateTime.UtcNow, cancellationToken);
        }
        public async Task CancelOtherOffersAsync(Guid orderId, Guid acceptedOfferId, CancellationToken cancellationToken)
        {
            var offers = await _context.OrderCaptainOffers
                .Where(x => x.OrderId == orderId && x.Id != acceptedOfferId && x.Status == CaptainOfferStatus.WAITING)
                .ToListAsync(cancellationToken);

            foreach (var offer in offers)
                offer.Status = CaptainOfferStatus.EXPIRED;
        }
        public async Task<bool> TryAcceptOfferAsync(Guid offerId, Guid captainId, Guid orderId, CancellationToken cancellationToken)
        {
            var affectedRows = await _context.OrderCaptainOffers
                .Where(x => x.Id == offerId && x.CaptainId == captainId && x.OrderId == orderId &&
                    x.Status == CaptainOfferStatus.WAITING && x.ExpiresAt > DateTime.UtcNow)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Status, CaptainOfferStatus.ACCEPTED)
                    .SetProperty(x => x.CaptainRespondedAt, DateTime.UtcNow), cancellationToken);
            return affectedRows == 1;
        }
        public async Task<bool> TryRejectOfferAsync(Guid offerId, Guid captainId, Guid orderId, CancellationToken cancellationToken)
        {
            var affectedRows = await _context.OrderCaptainOffers
             .Where(x => x.Id == offerId && x.CaptainId == captainId && x.OrderId == orderId &&
                 x.Status == CaptainOfferStatus.WAITING && x.ExpiresAt > DateTime.UtcNow)
             .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Status, CaptainOfferStatus.REJECTED)
                .SetProperty(x => x.CaptainRespondedAt, DateTime.UtcNow), cancellationToken);
            return affectedRows == 1;
        }
        public async Task<bool> TryExpireOfferAsync(Guid offerId)
        {
            var affectedRows = await _context.OrderCaptainOffers
                .Where(x => x.Id == offerId && x.Status == CaptainOfferStatus.WAITING && x.ExpiresAt <= DateTime.UtcNow)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Status, CaptainOfferStatus.EXPIRED)
                    .SetProperty(x => x.UpdatedAt, DateTime.UtcNow));
            return affectedRows == 1;
        }
        public async Task<List<Guid>> GetPreviouslyOfferedCaptainIdsAsync(Guid orderId, CancellationToken cancellationToken)
        {
            return await _context.OrderCaptainOffers
                .Where(x => x.OrderId == orderId)
                .Select(x => x.CaptainId)
                .Distinct()
                .ToListAsync(cancellationToken);
        }
        public async Task<int?> GetPreviousOfferFarePiastresAsync(Guid orderId, CancellationToken cancellationToken)
        {
            return await _context.OrderCaptainOffers
                .Where(x => x.OrderId == orderId)
                .OrderBy(x => x.CreatedAt)
                .Select(x => (int?)x.PassengerOfferedFarePiastres)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<OrderCaptainOffer?> GetByIdAsync(Guid offerId, CancellationToken cancellationToken)
        {
            return await _context.OrderCaptainOffers.FirstOrDefaultAsync(x => x.Id == offerId, cancellationToken);
        }
    }
}