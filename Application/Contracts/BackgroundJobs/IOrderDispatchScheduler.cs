namespace Application.Contracts.BackgroundJobs
{
    public interface IOrderDispatchScheduler
    {
        void Schedule(Guid orderId, Guid dispatchAttemptId, int farePiastres);
    }
}