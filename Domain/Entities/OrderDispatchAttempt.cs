using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class OrderDispatchAttempt : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public int AttemptNumber { get; set; } = 1;
        public DispatchAttemptStatus Status { get; set; } = DispatchAttemptStatus.SEARCHING;
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default!;
        public ICollection<OrderCaptainOffer> Offers { get; set; } = [];
    }
}