namespace Application.Features.Restaurant.Dtos
{
    public sealed class OptionItemDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public int PriceDeltaPiastres { get; set; }
        public bool IsDefault { get; set; }
        public bool IsAvailable { get; set; }
    }
}