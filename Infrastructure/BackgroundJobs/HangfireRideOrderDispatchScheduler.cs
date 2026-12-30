using Application.Contracts.BackgroundJobs;
using Domain.Enums;

namespace Infrastructure.BackgroundJobs
{
    public sealed class HangfireRideOrderDispatchScheduler : IRideOrderDispatchScheduler
    {
        public void Schedule(Guid orderId, Guid dispatchAttemptId, int farePiastres, string optionId, Gender? passengerGender)
        {
            BackgroundJob.Enqueue<RideOrderDispatchJob>(job => job.ExecuteAsync(orderId, dispatchAttemptId, farePiastres, optionId, passengerGender, CancellationToken.None));
        }
    }
}