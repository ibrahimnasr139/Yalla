using Domain.Abstractions;

namespace Domain.Entities
{
    public sealed class MenuItem : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsActive { get; set; }
        public string? ImageUrl { get; set; }
        public int SortOrder { get; set; }
        public int BasePricePiastres { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid MenuCategoryId { get; set; }
        public ICollection<MenuItemDiscount> ItemDiscounts { get; set; } = [];
        public ICollection<OfferItem> OfferItems { get; set; } = [];
        public MenuCategory MenuCategory { get; set; } = default!;
        public ICollection<CartItem> CartItems { get; set; } = [];
        public ICollection<DeliveryItem> DeliveryItems { get; set; } = [];
        public ICollection<MenuOptionGroup> MenuOptionGroups { get; set; } = [];
    }
}