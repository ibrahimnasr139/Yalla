using Application.Features.Captains.Dtos;

namespace Application.Contracts.Repositories
{
    public interface ICaptainRepository
    {
        Task CreateCaptainAsync(Captain captain, CancellationToken cancellationToken);
        Task<bool> ExistsByUserIdAsync(string userId, CancellationToken cancellationToken);
        Task<Captain?> GetCaptainByUserIdAsync(string userId, CancellationToken cancellationToken);
        Task<CaptainProfileDto> GetCaptainProfileAsync(string userId, CancellationToken cancellationToken);
        Task<CaptainVerificationDto> GetCaptainVerificationStatusAsync(string userId, Guid captainId, CancellationToken cancellationToken);
        Task<IReadOnlyCollection<Guid>> GetEligibleCaptainIdsAsync(IReadOnlyCollection<Guid> captainIds, CancellationToken cancellationToken);
        Task<IReadOnlyCollection<Guid>> GetEligibleRideCaptainIdsAsync(IReadOnlyCollection<Guid> captainIds,
            VehicleType vehicleType, VehicleCategory? vehicleCategory, Gender? passengerGender, CancellationToken cancellationToken);
        Task<List<Captain>> GetAvailableCaptainsForRideQuoteAsync(CancellationToken cancellationToken);
    }
}