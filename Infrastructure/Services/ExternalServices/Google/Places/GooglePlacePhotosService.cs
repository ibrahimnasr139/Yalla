using Application.Contracts.ExternalServices.Google.Places;
using Application.Contracts.ExternalServices.Google.Places.Dtos.Photos;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Infrastructure.Services.ExternalServices.Google.Places
{
    internal sealed class GooglePlacePhotosService : IGooglePlacePhotosService
    {
        private const int MaxWidthPx = 800;
        private readonly HttpClient _httpClient;
        private readonly GooglePlacesOptions _options;
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        public GooglePlacePhotosService(HttpClient httpClient, IOptions<GooglePlacesOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _httpClient.BaseAddress = new Uri(_options.BaseUrl);
        }
        public async Task<string?> GetPhotoUriAsync(string photoName, CancellationToken cancellationToken)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(photoName);

            var endpoint = $"{photoName}/media" + $"?maxWidthPx={MaxWidthPx}" + "&skipHttpRedirect=true";

            using var httpRequest = new HttpRequestMessage(HttpMethod.Get, endpoint);

            httpRequest.Headers.Add("X-Goog-Api-Key", _options.ApiKey);

            using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<GooglePlacePhotoResponse>(JsonOptions, cancellationToken);

            return string.IsNullOrWhiteSpace(result?.PhotoUri)
                ? null
                : result.PhotoUri;
        }
    }
}