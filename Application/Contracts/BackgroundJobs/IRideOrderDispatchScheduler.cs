namespace Application.Contracts.BackgroundJobs
{
    public interface IRideOrderDispatchScheduler
    {
        void Schedule(Guid orderId, Guid dispatchAttemptId, int farePiastres, string optionId, Gender? passengerGender);
    }
}
