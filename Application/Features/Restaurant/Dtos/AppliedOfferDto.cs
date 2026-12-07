namespace Application.Features.Restaurant.Dtos
{
    public sealed record AppliedOfferDto
    {
        public Guid OfferId { get; set; }
        public string Name { get; set; } = default!;
        public int DiscountPiastres { get; set; }
    }
}