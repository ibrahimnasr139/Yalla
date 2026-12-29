using Application.Contracts.Abstractions;

public sealed class OrderDispatchJob
{
    private readonly IOrderDispatchService _orderDispatchService;

    public OrderDispatchJob(IOrderDispatchService orderDispatchService)
    {
        _orderDispatchService = orderDispatchService;
    }
    public async Task ExecuteAsync(Guid orderId, Guid dispatchAttemptId, int farePiastres, CancellationToken cancellationToken)
    {
        await _orderDispatchService.DispatchAsync(orderId, dispatchAttemptId, farePiastres, cancellationToken);
    }
}