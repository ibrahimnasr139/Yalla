using Application.Contracts.ExternalServices.GooglePlaces.Dtos.Common;
namespace Application.Contracts.ExternalServices.GooglePlaces.Dtos.NearbySearch
{
    public sealed class NearbySearchResponse
    {
        public List<GooglePlaceDto> Places { get; set; } = [];
    }
}