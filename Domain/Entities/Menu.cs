using Domain.Abstractions;

namespace Domain.Entities
{
    public sealed class Menu : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string Name { get; set; } = default!;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = default!;
        public ICollection<MenuCategory> MenuCategories { get; set; } = [];
    }
}