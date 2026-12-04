using Domain.Abstractions;

namespace Domain.Entities
{
    public sealed class OrderOfferItem : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public int Quantity { get; set; }
        public decimal DiscountAmount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid OrderOfferId { get; set; }
        public OrderOffer OrderOffer { get; set; } = default!;
        //public Guid OrderItemId { get; set; }
        //public OrderItem OrderItem { get; set; } = default!;
    }
}