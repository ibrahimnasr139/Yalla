using Application.Contracts.BackgroundJobs;
using Domain.Enums;

namespace Infrastructure.BackgroundJobs
{
    public sealed class HangfireOfferExpirationScheduler : IOfferExpirationScheduler
    {
        private readonly IBackgroundJobClient _backgroundJobClient;
        public HangfireOfferExpirationScheduler(IBackgroundJobClient backgroundJobClient)
        {
            _backgroundJobClient = backgroundJobClient;
        }
        public void Schedule(Guid offerId, TimeSpan delay, string? optionId = null, Gender? passengerGender = null)
        {
            _backgroundJobClient.Schedule<OfferExpirationJob>(job => job.ExecuteAsync(offerId, optionId,
                passengerGender), delay);
        }
    }
}