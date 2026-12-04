using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public class StoreDeliveryOrder : IAuditable
    {
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default!;
        public string StoreNameSnapshot { get; set; } = string.Empty;
        public string PickupAddressSnapshot { get; set; } = string.Empty;
        public string StorePhoneSnapshot { get; set; } = string.Empty;
        public decimal PickupLatitude { get; set; }
        public decimal PickupLongitude { get; set; }
        public string DestinationLabel { get; set; } = string.Empty;
        public string DestinationAddress { get; set; } = string.Empty;
        public decimal DestinationLatitude { get; set; }
        public decimal DestinationLongitude { get; set; }
        public int EstimatedDistanceMeters { get; set; }
        public int EstimatedDurationSeconds { get; set; }
        public string? CustomerInstructions { get; set; }
        public int EstimatedItemsAmountPiastres { get; set; }
        public int ItemsSubtotalPiastres { get; set; }
        public int ActualReceiptAmountPiastres { get; set; }
        public ReceiptStatus ReceiptStatus { get; set; }
        public SourceType Source { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid CartId { get; set; }
        public Cart Cart { get; set; } = default!;
        public Guid StoreId { get; set; }
        public Store Store { get; set; } = default!;
        public ICollection<DeliveryItem> DeliveryItems { get; set; } = [];
    }
}