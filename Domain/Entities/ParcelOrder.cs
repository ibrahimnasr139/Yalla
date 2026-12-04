using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class ParcelOrder : IAuditable
    {
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default!;
        public string PickupLabel { get; set; } = string.Empty;
        public decimal PickupLatitude { get; set; }
        public decimal PickupLongitude { get; set; }
        public string DestinationLabel { get; set; } = string.Empty;
        public decimal DestinationLatitude { get; set; }
        public decimal DestinationLongitude { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string SenderPhone { get; set; } = string.Empty;
        public string ReceiverName { get; set; } = string.Empty;
        public string ReceiverPhone { get; set; } = string.Empty;
        public PackageType PackageType { get; set; }
        public PackageSize PackageSize { get; set; }
        public string PackageDescription { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public bool IsFragile { get; set; }
        public int DeclaredValuePiastres { get; set; }
        public PaidBy PaidBy { get; set; }
        public string? DeliveryNotes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}