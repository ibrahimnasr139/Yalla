using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;

namespace Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRoute
{
    public sealed class ComputeRouteRequest
    {
        public RouteLocation Origin { get; set; } = default!;
        public RouteLocation Destination { get; set; } = default!;
        public string TravelMode => "DRIVE";
        public string RoutingPreference => "TRAFFIC_AWARE";
    }
}