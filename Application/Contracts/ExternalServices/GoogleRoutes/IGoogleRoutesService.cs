using Application.Contracts.ExternalServices.GoogleRoutes.Dtos;

namespace Application.Contracts.ExternalServices.GoogleRoutes
{
    public interface IGoogleRoutesService
    {
        Task<IReadOnlyList<RouteMatrixElementDto>> ComputeRouteMatrixAsync(RouteMatrixRequest request, CancellationToken cancellationToken);
    }
}