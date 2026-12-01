using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;

namespace Application.Contracts.ExternalServices.Google.Places.Dtos.TextSearch
{
    public sealed class TextSearchResponse
    {
        public List<GooglePlaceDto> Places { get; set; } = [];
        public string? NextPageToken { get; set; }
    }
}