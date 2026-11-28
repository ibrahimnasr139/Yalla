using Domain.Abstractions;

namespace Domain.Entities
{
    public sealed class Restaurant : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string GooglePlaceId { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string? LogoUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Menu Menu { get; set; } = default!;
        public ICollection<Offer> Offers { get; set; } = [];
        public ICollection<Cart> Carts { get; set; } = [];
        public ICollection<Order> Orders { get; set; } = [];
    }
}