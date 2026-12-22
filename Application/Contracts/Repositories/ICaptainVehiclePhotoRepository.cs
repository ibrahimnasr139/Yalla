namespace Application.Contracts.Repositories
{
    public interface ICaptainVehiclePhotoRepository
    {
        Task CreateCaptainVehiclePhotosAsync(IEnumerable<CaptainVehiclePhoto> captainVehiclePhotos, CancellationToken cancellationToken);
    }
}