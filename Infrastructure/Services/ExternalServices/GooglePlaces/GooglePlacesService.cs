using Application.Contracts.ExternalServices.GooglePlaces;
using Application.Contracts.ExternalServices.GooglePlaces.Dtos.NearbySearch;
using Domain.Enums;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Infrastructure.Services.ExternalServices.GooglePlaces
{
    internal sealed class GooglePlacesService : IGooglePlacesService
    {
        private readonly HttpClient _httpClient;
        private readonly GooglePlacesOptions _options;
        private const string NearbySearchEndpoint = "./places:searchNearby";
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
        public GooglePlacesService(HttpClient httpClient, IOptions<GooglePlacesOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _httpClient.BaseAddress = new Uri(_options.BaseUrl);
        }

        public async Task<NearbySearchResponse> SearchNearbyAsync(NearbySearchRequest request, CancellationToken cancellationToken)
        {
            ValidateRequest(request);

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
        private static void ValidateRequest(NearbySearchRequest request)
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
        private static string GetGooglePlaceType(GooglePlaceType type)
        {
            return type switch
            {
                GooglePlaceType.RESTAURANT => "restaurant",
                GooglePlaceType.SUPERMARKET => "supermarket",
                GooglePlaceType.PHARMACY => "pharmacy",

                _ => throw new ArgumentOutOfRangeException(
                    nameof(type),
                    "نوع المكان غير مدعوم.")
            };
        }
    }
}