using Domain.Abstractions;

namespace Domain.Entities
{
    public sealed class DeliveryReceipt : IAuditable
    {
        public Guid Id { get; set; }
        public int AmountPiastres { get; set; }
        public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid StoreDeliveryOrderId { get; set; }
        public StoreDeliveryOrder StoreDeliveryOrder { get; set; } = default!;
        public Guid FileUploadId { get; set; }
        public FileUpload FileUpload { get; set; } = default!;
    }
}