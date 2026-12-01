using Application.Contracts.ExternalServices.Google.Routes.Dtos;

namespace Application.Contracts.ExternalServices.Google.Routes
{
    public interface IGoogleRoutesService
    {
        Task<IReadOnlyList<RouteMatrixElementDto>> ComputeRouteMatrixAsync(RouteMatrixRequest request, CancellationToken cancellationToken);
    }
}