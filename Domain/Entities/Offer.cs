using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class Offer : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public OfferType OfferType { get; set; }
        public DiscountType? DiscountType { get; set; }
        public decimal? DiscountValue { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTimeOffset StartAt { get; set; }
        public DateTimeOffset? EndAt { get; set; }
        public Guid RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = default!;
        public ICollection<OfferItem> OfferItems { get; set; } = [];
        public ICollection<OrderOffer> OrderOffers { get; set; } = [];
    }
}