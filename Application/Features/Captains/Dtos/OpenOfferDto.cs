using Application.Features.Orders.Dtos;

namespace Application.Features.Captains.Dtos
{
    public sealed class OpenOfferDto
    {
        public Guid OfferId { get; set; }
        public Guid OrderId { get; set; }
        public string OrderNumber { get; set; } = default!;
        public string ServiceType { get; set; } = default!;
        public PickupDto Pickup { get; set; } = new();
        public PickupDto Destination { get; set; } = new();
        public int? PickupDistanceMeters { get; set; }
        public int? PickupEtaSeconds { get; set; }
        public int TripDistanceMeters { get; set; }
        public int TripDurationSeconds { get; set; }
        public PricingDto Pricing { get; set; } = new();
        public DateTime ExpiresAt { get; set; }
        public OfferDetailsDto Details { get; set; } = new();
    }
}