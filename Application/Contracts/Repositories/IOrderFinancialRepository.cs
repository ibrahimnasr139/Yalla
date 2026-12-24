using Application.Features.Captains.Dtos;

namespace Application.Contracts.Repositories
{
    public interface IOrderFinancialRepository
    {
        Task<CaptainTodayStatsDto> GetCaptainTodayStatsAsync(Guid captainId, CancellationToken cancellationToken);
    }
}