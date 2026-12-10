using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class OrderPayment : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public Purpose Purpose { get; set; }
        public PaymentMethod Method { get; set; }
        public PaymentStatus Status { get; set; } = PaymentStatus.PENDING;
        public int AmountPiastres { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default!;
    }
}