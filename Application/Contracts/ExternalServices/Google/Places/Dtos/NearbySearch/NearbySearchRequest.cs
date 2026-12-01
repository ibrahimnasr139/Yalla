namespace Application.Contracts.ExternalServices.Google.Places.Dtos.NearbySearch
{
    public sealed record NearbySearchRequest(
        double Latitude,
        double Longitude,
        Domain.Enums.GooglePlaceType PlaceType,
        double Radius = 10_000,
        int MaxResultCount = 20);
}