using Domain.Abstractions;

namespace Domain.Entities
{
    public sealed class OrderItem : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string ItemName { get; set; } = default!;
        public decimal UnitPrice { get; set; }
        public decimal ItemDiscountAmount { get; set; }
        public decimal OfferDiscountAmount { get; set; }
        public decimal FinalUnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default!;
        public Guid MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; } = default!;
        public ICollection<OrderOfferItem> OrderOfferItems { get; set; } = [];
    }
}