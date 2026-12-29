using Domain.Abstractions;

namespace Domain.Entities
{
    public sealed class OrderRating : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public int Stars { get; set; }
        public string? Comment { get; set; }
        public int TipPiastres { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default!;
        public Guid PassengerId { get; set; }
        public Passenger Passenger { get; set; } = default!;
        public Guid CaptainId { get; set; }
        public Captain Captain { get; set; } = default!;
    }
}