using Application.Features.Captains.Dtos;

namespace Application.Contracts.Repositories
{
    public interface IOrderCaptainOfferRepository
    {
        Task<List<OpenOfferDto>> GetOpenOffersByCaptainIdAsync(Guid captainId, CancellationToken cancellationToken);
    }
}