using Application.Contracts.BackgroundJobs;
using Domain.Enums;

namespace Infrastructure.BackgroundJobs
{
    public sealed class HangfireDispatchRetryScheduler : IDispatchRetryScheduler
    {
        public void Schedule(Guid dispatchAttemptId, int farePiastres, string? optionId = null, Gender? passengerGender = null)
        {
            BackgroundJob.Enqueue<DispatchRetryJob>(job => job.ExecuteAsync(dispatchAttemptId, farePiastres, optionId,
                passengerGender, CancellationToken.None));
        }
    }
}