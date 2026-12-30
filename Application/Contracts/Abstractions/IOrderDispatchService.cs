namespace Application.Contracts.Abstractions
{
    public interface IOrderDispatchService
    {
        Task DispatchAsync(Guid orderId, Guid dispatchAttemptId, int farePiastres, CancellationToken cancellationToken);
        Task DispatchAsync(Guid orderId, Guid dispatchAttemptId, int farePiastres, string? optionId,
            Gender? passengerGender, CancellationToken cancellationToken);
    }
}