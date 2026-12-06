namespace Application.Features.Restaurant.Dtos
{
    public sealed class MenuOfferDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public OfferType OfferType { get; set; }
        public DateTimeOffset? EndAt { get; set; }
        public List<OfferItemDto> Items { get; set; } = [];
    }
}