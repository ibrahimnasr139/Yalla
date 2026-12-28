using Application.Features.Captains.Dtos;

namespace Application.Contracts.Repositories
{
    public interface IOrderCaptainOfferRepository
    {
        Task CreateOrderCaptainOffersAsync(IEnumerable<OrderCaptainOffer> offers, CancellationToken cancellationToken);
        Task<bool> CaptainHasOrderOffer(Guid captainId, CancellationToken cancellationToken);
        Task<List<OpenOfferDto>> GetOpenOffersByCaptainIdAsync(Guid captainId, CancellationToken cancellationToken);
        Task<OrderCaptainOffer?> GetCaptainOfferByOrderIdAsync(Guid captainId, Guid orderId, CancellationToken cancellationToken);
        Task CancelOtherOffersAsync(Guid orderId, Guid acceptedOfferId, CancellationToken cancellationToken);
        Task<bool> TryAcceptOfferAsync(Guid offerId, Guid captainId, Guid orderId, CancellationToken cancellationToken);
        Task<bool> TryRejectOfferAsync(Guid offerId, Guid captainId, Guid orderId, CancellationToken cancellationToken);
        Task<bool> TryExpireOfferAsync(Guid offerId);
        Task<List<Guid>> GetPreviouslyOfferedCaptainIdsAsync(Guid orderId, CancellationToken cancellationToken);
        Task<int?> GetPreviousOfferFarePiastresAsync(Guid orderId, CancellationToken cancellationToken);
        Task<OrderCaptainOffer?> GetByIdAsync(Guid offerId, CancellationToken cancellationToken);
    }
}