using System.Text.Json.Serialization;

namespace Application.Contracts.ExternalServices.Google.Geocoding.Dtos
{
    public sealed class ReverseGeocode
    {
        public sealed class ReverseGeocodeResponse
        {
            [JsonPropertyName("status")]
            public string Status { get; set; } = string.Empty;

            [JsonPropertyName("error_message")]
            public string? ErrorMessage { get; set; }

            [JsonPropertyName("results")]
            public List<GeocodeResultDto> Results { get; set; } = [];
        }
        public sealed class GeocodeResultDto
        {
            [JsonPropertyName("formatted_address")]
            public string FormattedAddress { get; set; } = string.Empty;

            [JsonPropertyName("address_components")]
            public List<AddressComponentDto> AddressComponents { get; set; } = [];
        }
        public sealed class AddressComponentDto
        {
            [JsonPropertyName("long_name")]
            public string LongName { get; set; } = string.Empty;

            [JsonPropertyName("short_name")]
            public string ShortName { get; set; } = string.Empty;

            [JsonPropertyName("types")]
            public List<string> Types { get; set; } = [];
        }
    }
}
