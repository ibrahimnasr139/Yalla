namespace Application.Contracts.ExternalServices.GooglePlaces
{
    public interface IGooglePlacePhotosService
    {
        Task<string?> GetPhotoUriAsync(string photoName, CancellationToken cancellationToken);
    }
}