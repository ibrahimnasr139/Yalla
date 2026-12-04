using Domain.Abstractions;

namespace Domain.Entities
{
    public sealed class MenuOption : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string Name { get; set; } = default!;
        public int PriceDeltaPiastres { get; set; }
        public bool IsDefault { get; set; }
        public bool IsAvailable { get; set; }
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid MenuOptionGroupId { get; set; }
        public MenuOptionGroup MenuOptionGroup { get; set; } = default!;
        public ICollection<CartItemOption> CartItemOptions { get; set; } = [];
    }
}