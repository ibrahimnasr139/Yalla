namespace Application.Features.Restaurant.Dtos
{
    public sealed class MenuItemDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public int PricePiastres { get; set; }
        public bool IsAvailable { get; set; }
        public List<OptionGroupDto>? OptionGroups { get; set; }
        public DiscountItemDto? Discount { get; set; }
    }
}