namespace Application.Features.Restaurant.Dtos
{
    public sealed class DiscountItemDto
    {
        public DiscountType Type { get; set; }
        public decimal Value { get; set; }
        public int DiscountedPricePiastres { get; set; }
        public DateTimeOffset? EndAt { get; set; }
    }
}