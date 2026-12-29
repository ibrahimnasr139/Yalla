using Application.Contracts.Abstractions;
using Domain.Enums;

namespace Infrastructure.BackgroundJobs
{
    public sealed class DispatchRetryJob
    {
        private readonly IOrderCaptainOfferRepository _orderCaptainOfferRepository;
        private readonly IOrderDispatchAttemptRepository _dispatchAttemptRepository;
        private readonly IOrderDispatchService _orderDispatchService;
        private readonly IOrderRepository _orderRepository;
        public DispatchRetryJob(IOrderDispatchAttemptRepository dispatchAttemptRepository, IOrderRepository orderRepository,
            IOrderCaptainOfferRepository orderCaptainOfferRepository, IOrderDispatchService orderDispatchService)
        {
            _orderCaptainOfferRepository = orderCaptainOfferRepository;
            _dispatchAttemptRepository = dispatchAttemptRepository;
            _orderDispatchService = orderDispatchService;
            _orderRepository = orderRepository;
        }
        public async Task ExecuteAsync(Guid dispatchAttemptId, CancellationToken cancellationToken)
        {
            var currentAttempt = await _dispatchAttemptRepository.GetByIdAsync(dispatchAttemptId, cancellationToken);
            if (currentAttempt is null || currentAttempt.Status != DispatchAttemptStatus.SEARCHING)
                return;

            var order = await _orderRepository.GetOrderForDispatchRetryAsync(currentAttempt.OrderId, cancellationToken);
            if (order is null || order.Status != OrderStatus.SEARCHING)
                return;

            var farePiastres = await _orderCaptainOfferRepository.GetPreviousOfferFarePiastresAsync(order.Id, cancellationToken);
            if (farePiastres is null)
                return;

            var exhausted = await _dispatchAttemptRepository.TryExhaustOrderDispatchAsync(dispatchAttemptId, cancellationToken);
            if (!exhausted)
                return;

            var nextAttempt = new OrderDispatchAttempt
            {
                OrderId = order.Id,
                AttemptNumber = currentAttempt.AttemptNumber + 1
            };

            await _dispatchAttemptRepository.CreateOrderDispatchAttemptAsync(nextAttempt, cancellationToken);
            await _orderDispatchService.DispatchAsync(order.Id, nextAttempt.Id, farePiastres.Value, cancellationToken);
        }
    }
}