namespace Application.Features.Restaurant.Dtos
{
    public sealed class OfferItemDto
    {
        public Guid MenuItemId { get; set; }
        public int Quantity { get; set; }
        public OfferItemRole Role { get; set; }
    }
}