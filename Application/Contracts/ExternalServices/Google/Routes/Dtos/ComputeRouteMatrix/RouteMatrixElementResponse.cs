namespace Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix
{
    public sealed class RouteMatrixElementResponse
    {
        public int OriginIndex { get; set; }

        public int DestinationIndex { get; set; }

        public RouteMatrixStatusDto? Status { get; set; }

        public int? DistanceMeters { get; set; }

        public string? Duration { get; set; }

        public string? Condition { get; set; }
    }
    public sealed class RouteMatrixStatusDto
    {
        public int Code { get; set; }

        public string? Message { get; set; }
    }
}