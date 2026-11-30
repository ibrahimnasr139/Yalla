using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class Order : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string OrderNumber { get; set; } = null!;
        public OrderStatus Status { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal TotalAmount { get; set; }
        public string DeliveryAddress { get; set; } = default!; 
        public string? CustomerNotes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid PassengerId { get; set; }
        public Passenger Passenger { get; set; } = default!;
        public Guid RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = default!;
        public ICollection<OrderItem> OrderItems { get; set; } = [];
        public ICollection<OrderOffer> OrderOffers { get; set; } = [];
    }
}