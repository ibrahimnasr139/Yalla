using Application.Contracts.BackgroundJobs;

namespace Infrastructure.BackgroundJobs
{
    public sealed class HangfireDispatchRetryScheduler : IDispatchRetryScheduler
    {
        public void Schedule(Guid dispatchAttemptId, int farePiastres)
        {
            BackgroundJob.Enqueue<DispatchRetryJob>(job => job.ExecuteAsync(dispatchAttemptId, farePiastres, CancellationToken.None));
        }
    }
}