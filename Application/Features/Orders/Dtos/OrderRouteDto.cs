namespace Application.Features.Orders.Dtos
{
    public sealed class OrderRouteDto
    {
        public string Polyline { get; set; } = default!;
        public int DistanceMeters { get; set; }
        public int DurationSeconds { get; set; }
    }
}