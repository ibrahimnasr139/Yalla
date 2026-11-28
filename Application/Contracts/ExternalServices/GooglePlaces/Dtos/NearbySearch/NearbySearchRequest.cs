namespace Application.Contracts.ExternalServices.GooglePlaces.Dtos.NearbySearch
{
    public sealed record NearbySearchRequest(
        double Latitude,
        double Longitude,
        Domain.Enums.GooglePlaceType PlaceType,
        double Radius = 5000,
        int MaxResultCount = 20);
}