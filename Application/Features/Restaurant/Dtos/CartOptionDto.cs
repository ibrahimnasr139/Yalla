namespace Application.Features.Restaurant.Dtos
{
    public sealed record CartOptionDto
    {
        public Guid MenuOptionId { get; set; }
        public string GroupName { get; set; } = default!;
        public string Name { get; set; } = default!;
        public int PriceDeltaPiastres { get; set; }
    }
}