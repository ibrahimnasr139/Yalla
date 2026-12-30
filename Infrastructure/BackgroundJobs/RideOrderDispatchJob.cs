using Application.Contracts.Abstractions;
using Domain.Enums;

namespace Infrastructure.BackgroundJobs
{
    public sealed class RideOrderDispatchJob
    {
        private readonly IOrderDispatchService _orderDispatchService;

        public RideOrderDispatchJob(IOrderDispatchService orderDispatchService)
        {
            _orderDispatchService = orderDispatchService;
        }

        public Task ExecuteAsync(Guid orderId, Guid dispatchAttemptId, int farePiastres, string optionId, Gender? passengerGender, CancellationToken cancellationToken)
        {
            return _orderDispatchService.DispatchAsync(orderId, dispatchAttemptId, farePiastres, optionId, passengerGender, cancellationToken);
        }
    }
}