using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class DeliveryItem : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string Name { get; set; } = default!;
        public string? Details { get; set; }
        public decimal Quantity { get; set; }
        public string? Unit { get; set; }
        public string? Notes { get; set; }
        public int EstimatedUnitPricePiastres { get; set; }
        public int? UnitPricePiastres { get; set; }
        public int? LineTotalPiastres { get; set; }
        public DeliveryStatus? Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid StoreDeliveryOrderId { get; set; }
        public StoreDeliveryOrder StoreDeliveryOrder { get; set; } = default!;
        public Guid? MenuItemId { get; set; }
        public MenuItem? MenuItem { get; set; }
    }
}