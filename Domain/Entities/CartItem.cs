using Domain.Abstractions;

namespace Domain.Entities
{
    public sealed class CartItem : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public int Quantity { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid CartId { get; set; }
        public Cart Cart { get; set; } = default!;
        public Guid MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; } = default!;
        public ICollection<CartItemOption> CartItemOptions { get; set; } = [];
    }
}