namespace Application.Features.Restaurant.Dtos
{
    public sealed record RestaurantCartDto
    {
        public CartDto? Cart { get; set; }
    }
}