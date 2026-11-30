using Domain.Abstractions;

namespace Domain.Entities
{
    public sealed class Cart : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid PassengerId { get; set; }
        public Passenger Passenger { get; set; } = default!;
        public Guid RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = default!;
        public ICollection<CartItem> CartItems { get; set; } = [];
    }
}