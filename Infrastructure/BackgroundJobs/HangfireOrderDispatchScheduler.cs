using Application.Contracts.BackgroundJobs;

namespace Infrastructure.BackgroundJobs
{
    public sealed class HangfireOrderDispatchScheduler : IOrderDispatchScheduler
    {
        public void Schedule(Guid orderId, Guid dispatchAttemptId, int farePiastres)
        {
            BackgroundJob.Enqueue<OrderDispatchJob>(job => job.ExecuteAsync(orderId, dispatchAttemptId, farePiastres, CancellationToken.None));
        }
    }
}