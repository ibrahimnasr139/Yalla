using Application.Contracts.ExternalServices.GooglePlaces.Dtos.Common;

namespace Application.Contracts.ExternalServices.GooglePlaces.Dtos.TextSearch
{
    public sealed class TextSearchResponse
    {
        public List<GooglePlaceDto> Places { get; set; } = [];
        public string? NextPageToken { get; set; }
    }
}