using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class RideOrder : IAuditable
    {
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default!;
        public VehicleType VehicleType { get; set; }
        public double PickupLatitude { get; set; }
        public double PickupLongitude { get; set; }
        public string PickupAddress { get; set; } = default!;
        public double DestinationLatitude { get; set; }
        public double DestinationLongitude { get; set; }
        public string DestinationAddress { get; set; } = default!;
        public int EstimatedDistanceMeters { get; set; }
        public int EstimatedDurationSeconds { get; set; }
        public int PassengerOfferedFarePiastres { get; set; }
        public int? AgreedFarePiastres { get; set; }
        public string? PassengerNote { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}