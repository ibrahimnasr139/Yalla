using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class Store : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string GooglePlaceId { get; set; } = default!;
        public string Name { get; set; } = default!;
        public GooglePlaceType Category { get; set; }
        public string? Cuisine { get; set; }
        public decimal? Rating { get; set; }
        public int RatingCount { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public bool? IsOpen { get; set; }
        public string? Address { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string? Phone { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Menu? Menu { get; set; } = default!;
        public ICollection<Cart> Carts { get; set; } = [];
        public ICollection<Offer> Offers { get; set; } = [];
        public ICollection<StoreDeliveryOrder> StoreDeliveryOrders { get; set; } = [];
    }
}