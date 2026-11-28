using Domain.Abstractions;

namespace Domain.Entities
{
    public sealed class MenuCategory : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid MenuId { get; set; }
        public Menu Menu { get; set; } = default!;
        public ICollection<MenuItem> MenuItems { get; set; } = [];
    }
}