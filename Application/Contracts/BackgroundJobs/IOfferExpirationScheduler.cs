namespace Application.Contracts.BackgroundJobs
{
    public interface IOfferExpirationScheduler
    {
        void Schedule(Guid offerId, TimeSpan delay);
    }
}