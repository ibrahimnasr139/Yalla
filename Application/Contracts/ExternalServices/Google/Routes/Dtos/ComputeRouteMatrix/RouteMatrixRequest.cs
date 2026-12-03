namespace Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix
{
    public sealed class RouteMatrixRequest
    {
        public required RouteLocation Origin { get; init; }

        public required IReadOnlyCollection<RouteLocation> Destinations { get; init; }

        public string TravelMode { get; init; } = "DRIVE";

        public string RoutingPreference { get; init; } = "TRAFFIC_AWARE";
    }
    public sealed record RouteLocation(double Latitude, double Longitude);
}