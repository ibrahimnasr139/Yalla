namespace Application.Contracts.Repositories
{
    public interface IRideOrderRepository
    {
        Task CreateRideOrderAsync(RideOrder rideOrder, CancellationToken cancellationToken);
    }
}