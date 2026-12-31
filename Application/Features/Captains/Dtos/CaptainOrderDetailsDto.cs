using Application.Features.Orders.Dtos;

namespace Application.Features.Captains.Dtos
{
    public sealed class CaptainOrderDetailsDto
    {
        public Guid OrderId { get; set; }
        public string OrderNumber { get; set; } = null!;
        public ServiceType ServiceType { get; set; }
        public OrderStatus Status { get; set; }
        public PickupDto Pickup { get; set; } = null!;
        public PickupDto Destination { get; set; } = null!;
        public OrderPricingDto Pricing { get; set; } = null!;
        public DateTime? AcceptedAt { get; set; }
        public string? CancelledBy { get; set; }
        public OrderDetailsDto Details { get; set; } = null!;
        public PassengerDto Passenger { get; set; } = null!;
        public OrderTimelineDto? Timeline { get; set; }
        public string? CancelReason { get; set; }
        public int? RatingStars { get; set; }
        public int? DistanceMeters { get; set; }
        public int? DurationSeconds { get; set; }
    }
}