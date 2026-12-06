namespace Application.Features.Restaurant.Dtos
{
    public sealed class RestaurantMenuDto
    {
        public Guid RestaurantId { get; set; }
        public List<MenuCategoryDto> Categories { get; set; } = [];
        public List<MenuOfferDto> Offers { get; set; } = [];
        public DateTime? UpdatedAt { get; set; }
    }
}