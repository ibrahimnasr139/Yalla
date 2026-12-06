namespace Application.Features.Restaurant.Dtos
{
    public sealed class MenuCategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public List<MenuItemDto> Items { get; set; } = new();
    }
}