namespace Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRoute
{
    public sealed class ComputeRouteResponse
    {
        public List<GoogleRouteDto> Routes { get; set; } = [];
    }
    public sealed class GoogleRouteDto
    {
        public int DistanceMeters { get; set; }
        public string Duration { get; set; } = string.Empty;
        public GoogleRoutePolylineDto Polyline { get; set; } = new();
    }
    public sealed class GoogleRoutePolylineDto
    {
        public string EncodedPolyline { get; set; } = string.Empty;
    }
}