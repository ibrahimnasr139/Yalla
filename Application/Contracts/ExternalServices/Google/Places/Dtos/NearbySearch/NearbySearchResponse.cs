using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;

namespace Application.Contracts.ExternalServices.Google.Places.Dtos.NearbySearch
{
    public sealed class NearbySearchResponse
    {
        public List<GooglePlaceDto> Places { get; set; } = [];
    }
}