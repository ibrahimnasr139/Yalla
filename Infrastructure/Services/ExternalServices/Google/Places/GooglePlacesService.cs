using Application.Contracts.ExternalServices.Google.Places;
using Application.Contracts.ExternalServices.Google.Places.Dtos.NearbySearch;
using Application.Contracts.ExternalServices.Google.Places.Dtos.PlaceDetails;
using Application.Contracts.ExternalServices.Google.Places.Dtos.TextSearch;
using Domain.Enums;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Text.Json;

namespace Infrastructure.Services.ExternalServices.Google.Places
{
    internal sealed class GooglePlacesService : IGooglePlacesService
    {
        private readonly HttpClient _httpClient;
        private readonly GooglePlacesOptions _options;
        private const string NearbySearchEndpoint = "./places:searchNearby";
        private const string TextSearchEndpoint = "./places:searchText";
        private const string PlaceDetailsEndpoint = "./places/{0}";
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
        public GooglePlacesService(HttpClient httpClient, IOptions<GooglePlacesOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _httpClient.BaseAddress = new Uri(_options.BaseUrl);
        }
        public async Task<NearbySearchResponse> SearchNearbyAsync(NearbySearchRequest request, CancellationToken cancellationToken)
        {
            ValidateNearbySearchRequest(request);

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, NearbySearchEndpoint);

            httpRequest.Headers.Add("X-Goog-Api-Key", _options.ApiKey);
            httpRequest.Headers.Add("X-Goog-FieldMask", GetNearbySearchFieldMask());

            httpRequest.Content = JsonContent.Create
            (
                new
                {
                    includedTypes = new[] { GetGooglePlaceType(request.PlaceType) },
                    maxResultCount = request.MaxResultCount,
                    rankPreference = "DISTANCE",
                    locationRestriction = new
                    {
                        circle = new
                        {
                            center = new
                            {
                                latitude = request.Latitude,
                                longitude = request.Longitude
                            },
                            radius = request.Radius
                        }
                    },
                    languageCode = "ar",
                    regionCode = "EG"
                },
                options: JsonOptions
            );

            using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<NearbySearchResponse>(JsonOptions, cancellationToken);
            return result ?? new NearbySearchResponse();
        }
        public async Task<TextSearchResponse> SearchTextAsync(TextSearchRequest request, CancellationToken cancellationToken)
        {
            ValidateTextSearchRequest(request);

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, TextSearchEndpoint);

            httpRequest.Headers.Add("X-Goog-Api-Key", _options.ApiKey);
            httpRequest.Headers.Add("X-Goog-FieldMask", GetTextSearchFieldMask());

            var requestBody = new Dictionary<string, object?>
            {
                ["textQuery"] = request.TextQuery.Trim(),
                ["pageSize"] = request.PageSize,
                ["languageCode"] = "ar",
                ["regionCode"] = "EG"
            };

            if (!string.IsNullOrWhiteSpace(request.PageToken))
                requestBody["pageToken"] = request.PageToken;

            if (request.Latitude.HasValue)
            {
                requestBody["rankPreference"] = "DISTANCE";
                requestBody["locationBias"] = new
                {
                    circle = new
                    {
                        center = new
                        {
                            latitude = request.Latitude.Value,
                            longitude = request.Longitude!.Value
                        },
                        radius = request.Radius!.Value
                    }
                };
            }

            httpRequest.Content = JsonContent.Create(requestBody, options: JsonOptions);
            using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<TextSearchResponse>(JsonOptions, cancellationToken);
            return result ?? new TextSearchResponse();
        }
        public async Task<PlaceDetailsResponse> GetPlaceDetailsAsync(string placeId, string? sessionToken, CancellationToken cancellationToken)
        {
            ValidatePlaceDetailsRequest(placeId);

            var endpoint = string.Format(CultureInfo.InvariantCulture, PlaceDetailsEndpoint, Uri.EscapeDataString(placeId));

            if (!string.IsNullOrWhiteSpace(sessionToken))
                endpoint += $"?sessionToken={Uri.EscapeDataString(sessionToken)}";

            using var httpRequest = new HttpRequestMessage(HttpMethod.Get, endpoint);

            httpRequest.Headers.Add("X-Goog-Api-Key", _options.ApiKey);
            httpRequest.Headers.Add("X-Goog-FieldMask", GetPlaceDetailsFieldMask());

            using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<PlaceDetailsResponse>(JsonOptions, cancellationToken);

            return result ?? new PlaceDetailsResponse();
        }

        private static void ValidateNearbySearchRequest(NearbySearchRequest request)
        {
            ArgumentNullException.ThrowIfNull(request, "طلب البحث لا يمكن أن يكون فارغًا.");

            if (request.Latitude is < -90 or > 90)
                throw new ArgumentOutOfRangeException(nameof(request.Latitude), "خط العرض يجب أن يكون بين -90 و90.");

            if (request.Longitude is < -180 or > 180)
                throw new ArgumentOutOfRangeException(nameof(request.Longitude), "خط الطول يجب أن يكون بين -180 و180.");

            if (request.Radius is <= 0 or > 50_000)
                throw new ArgumentOutOfRangeException(nameof(request.Radius), "نطاق البحث يجب أن يكون أكبر من صفر ولا يتجاوز 50000 متر.");

            if (request.MaxResultCount is < 1 or > 20)
                throw new ArgumentOutOfRangeException(nameof(request.MaxResultCount), "عدد النتائج يجب أن يكون بين 1 و20.");
        }
        private static void ValidateTextSearchRequest(TextSearchRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            if (string.IsNullOrWhiteSpace(request.TextQuery))
                throw new ArgumentException("نص البحث مطلوب.", nameof(request.TextQuery));

            if (request.PageSize is < 1 or > 20)
                throw new ArgumentOutOfRangeException(nameof(request.PageSize), "عدد النتائج يجب أن يكون بين 1 و20.");

            var hasLatitude = request.Latitude.HasValue;
            var hasLongitude = request.Longitude.HasValue;
            var hasRadius = request.Radius.HasValue;

            if (hasLatitude != hasLongitude || hasLatitude != hasRadius)
                throw new ArgumentException("يجب إرسال Latitude وLongitude وRadius معًا.");

            if (!hasLatitude)
                return;

            if (request.Latitude is < -90 or > 90)
                throw new ArgumentOutOfRangeException(nameof(request.Latitude));

            if (request.Longitude is < -180 or > 180)
                throw new ArgumentOutOfRangeException(nameof(request.Longitude));

            if (request.Radius is <= 0 or > 50_000)
                throw new ArgumentOutOfRangeException(nameof(request.Radius));
        }
        private static void ValidatePlaceDetailsRequest(string placeId)
        {
            if (string.IsNullOrWhiteSpace(placeId))
                throw new ArgumentException("Google Place ID is required.", nameof(placeId));
        }

        private static string GetNearbySearchFieldMask()
        {
            return string.Join(",",
                "places.id",
                "places.displayName",
                "places.formattedAddress",
                "places.location",
                "places.primaryType",
                "places.primaryTypeDisplayName",
                "places.types",
                "places.rating",
                "places.userRatingCount",
                "places.photos",
                "places.currentOpeningHours.openNow");
        }
        private static string GetTextSearchFieldMask()
        {
            return string.Join(",",
                "places.id",
                "places.displayName",
                "places.formattedAddress",
                "places.location",
                "places.primaryType",
                "places.primaryTypeDisplayName",
                "places.types",
                "places.rating",
                "places.userRatingCount",
                "places.photos",
                "places.currentOpeningHours.openNow",
                "nextPageToken");
        }
        private static string GetPlaceDetailsFieldMask()
        {
            return string.Join(",",
                "id",
                "displayName",
                "formattedAddress",
                "location",
                "primaryTypeDisplayName",
                "rating",
                "userRatingCount",
                "nationalPhoneNumber",
                "internationalPhoneNumber",
                "photos",
                "currentOpeningHours.openNow");
        }
        private static string GetGooglePlaceType(GooglePlaceType type)
        {
            return type switch
            {
                GooglePlaceType.RESTAURANT => "restaurant",
                GooglePlaceType.SUPERMARKET => "supermarket",
                GooglePlaceType.PHARMACY => "pharmacy",
                GooglePlaceType.BAKERY => "bakery",
                GooglePlaceType.PRODUCE => "produce",
                _ => throw new ArgumentOutOfRangeException(nameof(type), "نوع المكان غير مدعوم.")
            };
        }
    }
}