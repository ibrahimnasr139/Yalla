using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRoute;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;

namespace Application.Contracts.ExternalServices.Google.Routes
{
    public interface IGoogleRoutesService
    {
        Task<IReadOnlyList<RouteMatrixElementResponse>> ComputeRouteMatrixAsync(RouteMatrixRequest request, CancellationToken cancellationToken);
        Task<IReadOnlyList<RouteMatrixElementResponse>> ComputeRouteMatrixAsync(RouteMatrixMultipleOriginsRequest request, CancellationToken cancellationToken);
        Task<ComputeRouteResponse> ComputeRouteAsync(ComputeRouteRequest request, CancellationToken cancellationToken);
    }
}