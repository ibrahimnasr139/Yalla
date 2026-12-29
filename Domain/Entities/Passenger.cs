using Domain.Abstractions;

namespace Domain.Entities
{
    public sealed class Passenger : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public bool HasOnboarded { get; set; }
        public int TotalRides { get; set; }
        public int Rating { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;
        public ICollection<Cart> Carts { get; set; } = [];
        public ICollection<Order> Orders { get; set; } = [];
        public ICollection<OrderRating> OrderRatings { get; set; } = [];
    }
}