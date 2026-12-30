namespace Application.Features.Orders.Dtos
{
    public sealed class OrderQuoteDto
    {
        public ServiceType ServiceType { get; set; }
        public VehicleType VehicleType { get; set; }
        public int EstimatedDistanceMeters { get; set; }
        public int EstimatedDurationSeconds { get; set; }
        public QuoteRouteDto Route { get; set; } = null!;
        public List<QuoteOptionDto> Options { get; set; } = [];
    }
}