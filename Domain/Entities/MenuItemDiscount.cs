using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class MenuItemDiscount : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public DiscountType DiscountType { get; set; }
        public decimal DiscountValue { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset StartAt { get; set; }
        public DateTimeOffset? EndAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; } = default!;
    }
}