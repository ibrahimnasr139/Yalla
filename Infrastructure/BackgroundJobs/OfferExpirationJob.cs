using Application.Contracts.BackgroundJobs;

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
        public async Task ExecuteAsync(Guid offerId)
        {
            var offer = await _offerRepository.GetByIdAsync(offerId, CancellationToken.None);
            if (offer is null)
                return;

            var expired = await _offerRepository.TryExpireOfferAsync(offerId);
            if (!expired)
                return;

            _dispatchRetryScheduler.Schedule(offer.OrderDispatchAttemptId, offer.PassengerOfferedFarePiastres);
        }
    }
}