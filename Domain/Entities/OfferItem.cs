using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class OfferItem : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public int Quantity { get; set; }
        public OfferItemRole Role { get; set; }
        public DiscountType? RewardDiscountType { get; set; }
        public decimal? RewardDiscountValue { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid OfferId { get; set; }
        public Offer Offer { get; set; } = default!;
        public Guid MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; } = default!;
    }
}