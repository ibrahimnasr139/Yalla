using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class OrderOffer : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string OfferName { get; set; } = default!;
        public OfferType OfferType { get; set; }
        public decimal DiscountAmount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default!;
        public Guid? OfferId { get; set; }
        public Offer? Offer { get; set; }
        public ICollection<OrderOfferItem> OrderOfferItems { get; set; } = [];
    }
}