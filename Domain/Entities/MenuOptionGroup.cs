using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class MenuOptionGroup : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string Name { get; set; } = default!;
        public SelectionType SelectionType { get; set; }
        public bool IsRequired { get; set; }
        public int MinSelect { get; set; }
        public int MaxSelect { get; set; }
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; } = default!;
        public ICollection<MenuOption> MenuOptions { get; set; } = [];
    }
}