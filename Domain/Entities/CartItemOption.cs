using Domain.Abstractions;

namespace Domain.Entities
{
    public sealed class CartItemOption : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public Guid CartItemId { get; set; }
        public CartItem CartItem { get; set; } = default!;
        public Guid MenuOptionId { get; set; }
        public MenuOption MenuOption { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}