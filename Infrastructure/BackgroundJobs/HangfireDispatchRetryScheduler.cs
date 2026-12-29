using Application.Contracts.BackgroundJobs;

namespace Infrastructure.BackgroundJobs
{
    public sealed class HangfireDispatchRetryScheduler : IDispatchRetryScheduler
    {
        public void Schedule(Guid dispatchAttemptId)
        {
            BackgroundJob.Enqueue<DispatchRetryJob>(job => job.ExecuteAsync(dispatchAttemptId, CancellationToken.None));
        }
    }
}