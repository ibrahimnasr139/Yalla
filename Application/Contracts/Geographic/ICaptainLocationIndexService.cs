using Application.Features.Captains.Dtos;

namespace Application.Contracts.Geographic
{
    public interface ICaptainLocationIndexService
    {
        Task<bool> UpdateCaptainLocationAsync(Guid captainId, CaptainLocationDto location, CancellationToken cancellationToken);
        Task<CaptainLocationDto?> GetCaptainLocationAsync(Guid captainId, CancellationToken cancellationToken);
        Task<IReadOnlyCollection<Guid>> GetCaptainIdsByCellsAsync(IReadOnlyCollection<string> cellIds, CancellationToken cancellationToken);
        Task<IReadOnlyCollection<CaptainLocationDto>> GetCaptainLocationsAsync(IReadOnlyCollection<Guid> captainIds, CancellationToken cancellationToken);
    }
}