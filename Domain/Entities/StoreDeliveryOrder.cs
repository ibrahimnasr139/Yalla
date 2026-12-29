using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public class StoreDeliveryOrder : IAuditable
    {
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default!;
        public string StoreNameSnapshot { get; set; } = string.Empty;
        public string? StorePhoneSnapshot { get; set; }
        public string? CustomerInstructions { get; set; }
        public int? ItemsSubtotalPiastres { get; set; }
        public int? ActualReceiptAmountPiastres { get; set; }
        public ReceiptStatus ReceiptStatus { get; set; } = ReceiptStatus.PENDING;
        public SourceType Source { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid? CartId { get; set; }
        public Cart? Cart { get; set; }
        public Guid? StoreId { get; set; }
        public Store? Store { get; set; }
        public ICollection<DeliveryItem> DeliveryItems { get; set; } = [];
        public ICollection<DeliveryReceipt> DeliveryReceipts { get; set; } = [];
    }
}