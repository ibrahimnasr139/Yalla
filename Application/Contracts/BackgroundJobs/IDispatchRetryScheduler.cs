namespace Application.Contracts.BackgroundJobs
{
    public interface IDispatchRetryScheduler
    {
        void Schedule(Guid dispatchAttemptId, int farePiastres, string? optionId = null, Gender? passengerGender = null);
    }
}