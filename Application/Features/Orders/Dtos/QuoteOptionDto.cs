namespace Application.Features.Orders.Dtos
{
    public sealed class QuoteOptionDto
    {
        public string Id { get; set; } = null!;
        public VehicleType VehicleType { get; set; }
        public VehicleCategory? VehicleCategory { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int? EtaSeconds { get; set; }
        public long RecommendedFarePiastres { get; set; }
        public long MinimumFarePiastres { get; set; }
        public long MaximumSuggestedFarePiastres { get; set; }
        public string Currency { get; set; } = "EGP";
    }
}