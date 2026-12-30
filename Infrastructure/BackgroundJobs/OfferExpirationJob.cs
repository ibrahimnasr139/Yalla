using Application.Contracts.BackgroundJobs;
using Domain.Enums;

namespace Infrastructure.BackgroundJobs
{
    public sealed class OfferExpirationJob
    {
        private readonly IDispatchRetryScheduler _dispatchRetryScheduler;
        private readonly IOrderCaptainOfferRepository _offerRepository;
        public OfferExpirationJob(IOrderCaptainOfferRepository offerRepository, IDispatchRetryScheduler dispatchRetryScheduler)
        {
            _offerRepository = offerRepository;
            _dispatchRetryScheduler = dispatchRetryScheduler;
        }
        public async Task ExecuteAsync(Guid offerId, string? optionId = null, Gender? passengerGender = null)
        {
            var offer = await _offerRepository.GetByIdAsync(offerId, CancellationToken.None);
            if (offer is null)
                return;

            var expired = await _offerRepository.TryExpireOfferAsync(offerId);
            if (!expired)
                return;

            _dispatchRetryScheduler.Schedule(offer.OrderDispatchAttemptId, offer.PassengerOfferedFarePiastres,
                optionId, passengerGender);
        }
    }
}