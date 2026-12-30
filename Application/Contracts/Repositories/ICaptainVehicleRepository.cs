using Application.Features.Captains.Dtos;

namespace Application.Contracts.Repositories
{
    public interface ICaptainVehicleRepository
    {
        Task CreateCaptainVehicleAsync(CaptainVehicle captainVehicle, CancellationToken cancellationToken);
        Task<CaptainVehicleDetailsDto> GetCaptainVehicleDetailsAsync(Guid captainId, CancellationToken cancellationToken);
        Task<List<CaptainVehicle>> GetAllCaptainVehiclesByVehicleTypeAsync(CancellationToken cancellationToken);
    }
}