using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class Notification : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string Title { get; set; } = default!;
        public string Body { get; set; } = default!;
        public bool IsRead { get; set; }
        public NotificationType Type { get; set; }
        public DateTime? ReadAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default!;
        public Guid? CaptainDocumentId { get; set; }
        public CaptainDocument? CaptainDocument { get; set; }
    }
}