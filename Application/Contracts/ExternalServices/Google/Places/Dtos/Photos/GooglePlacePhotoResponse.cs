namespace Application.Contracts.ExternalServices.Google.Places.Dtos.Photos
{
    public sealed class GooglePlacePhotoResponse
    {
        public string Name { get; set; } = string.Empty;
        public string PhotoUri { get; set; } = string.Empty;
    }
}