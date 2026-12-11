namespace Application.Contracts.Repositories
{
    public interface ICaptainVehicleRepository
    {
        Task CreateCaptainVehicleAsync(CaptainVehicle captainVehicle, CancellationToken cancellationToken);
    }
}