using Application.Contracts.ExternalServices.Google.Geocoding;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Text.Json;
using static Application.Contracts.ExternalServices.Google.Geocoding.Dtos.ReverseGeocode;

namespace Infrastructure.Services.ExternalServices.Google.Geocoding
{
    internal sealed class GoogleGeocodingService : IGoogleGeocodingService
    {
        private readonly HttpClient _httpClient;
        private readonly GoogleGeocodingOptions _options;
        private const string ReverseGeocodeEndpoint = "json";
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        public GoogleGeocodingService(HttpClient httpClient, IOptions<GoogleGeocodingOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _httpClient.BaseAddress = new Uri(_options.BaseUrl);
        }
        public async Task<ReverseGeocodeResponse> ReverseGeocodeAsync(double latitude, double longitude, CancellationToken cancellationToken)
        {
            ValidateCoordinates(latitude, longitude);

            var latLng = string.Format(CultureInfo.InvariantCulture, "{0},{1}", latitude, longitude);

            var endpoint = $"{ReverseGeocodeEndpoint}" +
                $"?latlng={Uri.EscapeDataString(latLng)}" + $"&key={Uri.EscapeDataString(_options.ApiKey)}" +
                "&language=ar" + "&region=eg";

            using var httpRequest = new HttpRequestMessage(HttpMethod.Get, endpoint);

            using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ReverseGeocodeResponse>(JsonOptions, cancellationToken);

            return result ?? new ReverseGeocodeResponse();
        }

        private static void ValidateCoordinates(double latitude, double longitude)
        {
            if (!double.IsFinite(latitude) || latitude is < -90 or > 90)
            {
                throw new ArgumentOutOfRangeException(nameof(latitude), "خط العرض يجب أن يكون بين -90 و90.");
            }

            if (!double.IsFinite(longitude) || longitude is < -180 or > 180)
            {
                throw new ArgumentOutOfRangeException(nameof(longitude), "خط الطول يجب أن يكون بين -180 و180.");
            }
        }
    }
}