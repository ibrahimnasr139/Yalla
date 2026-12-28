using Application.Contracts.BackgroundJobs;

namespace Infrastructure.BackgroundJobs
{
    public sealed class HangfireOfferExpirationScheduler : IOfferExpirationScheduler
    {
        private readonly IBackgroundJobClient _backgroundJobClient;

        public HangfireOfferExpirationScheduler(IBackgroundJobClient backgroundJobClient)
        {
            _backgroundJobClient = backgroundJobClient;
        }
        public void Schedule(Guid offerId, TimeSpan delay)
        {
            _backgroundJobClient.Schedule<OfferExpirationJob>(job => job.ExecuteAsync(offerId), delay);
        }
    }
}