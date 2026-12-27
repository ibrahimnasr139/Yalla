namespace Application.Contracts.Repositories
{
    public interface IOrderAssignmentRepository
    {
        Task<bool> CaptainHasActiveAssignmentAsync(Guid captainId, CancellationToken cancellationToken);
        Task CreateOrderAssignmentAsync(OrderAssignment orderAssignment, CancellationToken cancellationToken);
    }
}