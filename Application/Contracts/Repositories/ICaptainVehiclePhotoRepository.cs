namespace Application.Contracts.Repositories
{
    public interface ICaptainVehiclePhotoRepository
    {
        Task CreateCaptainVehiclePhotosAsync(IEnumerable<CaptainVehiclePhoto> captainVehiclePhotos, CancellationToken cancellationToken);
        Task CreateCaptainVehiclePhotoAsync(CaptainVehiclePhoto captainVehiclePhoto, CancellationToken cancellationToken);
        Task<List<CaptainVehiclePhoto>> GetCaptainVehiclePhotosByTypeAsync(Guid vehicleId, VehiclePhotoType photoType, CancellationToken cancellationToken);
    }
}