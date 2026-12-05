using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class OrderAttachment : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public AttachmentPurpose Purpose { get; set; } = AttachmentPurpose.CUSTOMER_ITEM_REFERENCE;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid FileId { get; set; }
        public FileUpload File { get; set; } = default!;
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default!;
    }
}