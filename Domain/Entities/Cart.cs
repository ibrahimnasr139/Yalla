using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class Cart : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public CartStatus Status { get; set; } = CartStatus.ACTIVE;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public Guid PassengerId { get; set; }
        public Passenger Passenger { get; set; } = default!;
        public Guid StoreId { get; set; }
        public Store Store { get; set; } = default!;
        public ICollection<CartItem> CartItems { get; set; } = [];
        public ICollection<StoreDeliveryOrder> StoreDeliveryOrders { get; set; } = [];
    }
}