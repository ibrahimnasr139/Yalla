namespace Application.Contracts.ExternalServices.Google.Places
{
    public interface IGooglePlacePhotosService
    {
        Task<string?> GetPhotoUriAsync(string photoName, CancellationToken cancellationToken);
    }
}