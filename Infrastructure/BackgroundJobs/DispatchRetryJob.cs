using Application.Contracts.Abstractions;
using Domain.Enums;

namespace Infrastructure.BackgroundJobs
{
    public sealed class DispatchRetryJob
    {
        private const int MaxDispatchAttempts = 5;
        private readonly IOrderCaptainOfferRepository _orderCaptainOfferRepository;
        private readonly IOrderDispatchAttemptRepository _dispatchAttemptRepository;
        private readonly IOrderDispatchService _orderDispatchService;
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        public DispatchRetryJob(IOrderDispatchAttemptRepository dispatchAttemptRepository, IOrderRepository orderRepository,
            IOrderCaptainOfferRepository orderCaptainOfferRepository, IOrderDispatchService orderDispatchService, IUnitOfWork unitOfWork)
        {
            _orderCaptainOfferRepository = orderCaptainOfferRepository;
            _dispatchAttemptRepository = dispatchAttemptRepository;
            _orderDispatchService = orderDispatchService;
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
        }
        public Task ExecuteAsync(Guid dispatchAttemptId, CancellationToken cancellationToken)
        {
            return ExecuteAsync(dispatchAttemptId, null, null, null, cancellationToken);
        }
        public Task ExecuteAsync(Guid dispatchAttemptId, int farePiastres, CancellationToken cancellationToken)
        {
            return ExecuteAsync(dispatchAttemptId, farePiastres, null, null, cancellationToken);
        }
        public Task ExecuteAsync(Guid dispatchAttemptId, int farePiastres, string? optionId,
            Gender? passengerGender, CancellationToken cancellationToken)
        {
            return ExecuteAsync(dispatchAttemptId, (int?)farePiastres, optionId, passengerGender, cancellationToken);
        }
        private async Task ExecuteAsync(Guid dispatchAttemptId, int? scheduledFarePiastres, string? optionId,
            Gender? passengerGender, CancellationToken cancellationToken)
        {
            var currentAttempt = await _dispatchAttemptRepository.GetByIdAsync(dispatchAttemptId, cancellationToken);
            if (currentAttempt is null || currentAttempt.Status != DispatchAttemptStatus.SEARCHING)
                return;

            var order = await _orderRepository.GetOrderForDispatchRetryAsync(currentAttempt.OrderId, cancellationToken);
            if (order is null || order.Status != OrderStatus.SEARCHING)
                return;

            var farePiastres = scheduledFarePiastres ??
                await _orderCaptainOfferRepository.GetPreviousOfferFarePiastresAsync(order.Id, cancellationToken);
            if (farePiastres is null)
                return;

            if (currentAttempt.AttemptNumber >= MaxDispatchAttempts)
            {
                await _dispatchAttemptRepository.TryCancelOrderAndDispatchAsync(dispatchAttemptId, cancellationToken);
                return;
            }

            var exhausted = await _dispatchAttemptRepository.TryExhaustOrderDispatchAsync(dispatchAttemptId, cancellationToken);
            if (!exhausted)
                return;

            var nextAttempt = new OrderDispatchAttempt
            {
                OrderId = order.Id,
                AttemptNumber = currentAttempt.AttemptNumber + 1
            };

            await _dispatchAttemptRepository.CreateOrderDispatchAttemptAsync(nextAttempt, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);
            await _orderDispatchService.DispatchAsync(order.Id, nextAttempt.Id, farePiastres.Value, optionId,
                passengerGender, cancellationToken);
        }
    }
}