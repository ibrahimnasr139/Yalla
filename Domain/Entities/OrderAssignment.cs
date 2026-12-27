using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class OrderAssignment : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public OrderAssignmentStatus Status { get; set; } = OrderAssignmentStatus.ASSIGNED;
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CaptainArrivedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default!;
        public Guid CaptainId { get; set; }
        public Captain Captain { get; set; } = default!;
        public Guid AcceptedOfferId { get; set; }
        public OrderCaptainOffer AcceptedOffer { get; set; } = default!;
    }
}