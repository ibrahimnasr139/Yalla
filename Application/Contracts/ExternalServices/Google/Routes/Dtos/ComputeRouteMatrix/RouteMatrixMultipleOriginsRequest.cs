namespace Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix
{
    public sealed class RouteMatrixMultipleOriginsRequest
    {
        public IReadOnlyList<RouteLocation> Origins { get; set; } = [];

        public IReadOnlyList<RouteLocation> Destinations { get; set; } = [];

        public string TravelMode { get; set; } = "DRIVE";

        public string RoutingPreference { get; set; } = "TRAFFIC_AWARE";
    }
}