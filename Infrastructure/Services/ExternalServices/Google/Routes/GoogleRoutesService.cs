using Application.Contracts.ExternalServices.Google.Routes;
using Application.Contracts.ExternalServices.Google.Routes.Dtos;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Infrastructure.Services.ExternalServices.Google.Routes
{
    internal sealed class GoogleRoutesService : IGoogleRoutesService
    {
        private const string ComputeRouteMatrixEndpoint = "distanceMatrix/v2:computeRouteMatrix";
        private const string FieldMask = "originIndex,destinationIndex,status,condition,distanceMeters,duration";
        private const int MaxRouteElements = 625;
        private readonly HttpClient _httpClient;
        private readonly GoogleRoutesOptions _options;
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
        public GoogleRoutesService(HttpClient httpClient, IOptions<GoogleRoutesOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _httpClient.BaseAddress = new Uri(_options.BaseUrl);
        }
        public async Task<IReadOnlyList<RouteMatrixElementDto>> ComputeRouteMatrixAsync(RouteMatrixRequest request, CancellationToken cancellationToken)
        {
            ValidateRequest(request);

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, ComputeRouteMatrixEndpoint);
            
            httpRequest.Headers.Add("X-Goog-Api-Key", _options.ApiKey);
            httpRequest.Headers.Add("X-Goog-FieldMask", FieldMask);
            
            httpRequest.Content = JsonContent.Create
            (
                new
                {
                    origins = new[]
                    {
                        new
                        {
                            waypoint = new
                            {
                                location = new
                                {
                                    latLng = new
                                    {
                                        latitude = request.Origin.Latitude,
                                        longitude = request.Origin.Longitude
                                    }
                                }
                            }
                        }
                    },

                    destinations = request.Destinations.Select(destination => new
                    {
                        waypoint = new
                        {
                            location = new
                            {
                                latLng = new
                                {
                                    latitude = destination.Latitude,
                                    longitude = destination.Longitude
                                }
                            }
                        }
                    }),
                    travelMode = request.TravelMode,
                    routingPreference = request.RoutingPreference
                },
                options: JsonOptions
            );

            using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<List<RouteMatrixElementDto>>(JsonOptions, cancellationToken);
            return result ?? [];
        }
        private static void ValidateRequest(RouteMatrixRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            ValidateLocation(request.Origin);

            ArgumentNullException.ThrowIfNull(request.Destinations);

            if (request.Destinations.Count == 0)
                throw new ArgumentException("يجب إرسال وجهة واحدة على الأقل.", nameof(request.Destinations));

            if (request.Destinations.Count > MaxRouteElements)
                throw new ArgumentOutOfRangeException(nameof(request.Destinations), "عدد الوجهات يتجاوز الحد المسموح به.");

            foreach (var destination in request.Destinations)
                ValidateLocation(destination);
        }
        private static void ValidateLocation(RouteLocation location)
        {
            ArgumentNullException.ThrowIfNull(location);

            if (location.Latitude is < -90 or > 90)
                throw new ArgumentOutOfRangeException(nameof(location.Latitude), "خط العرض يجب أن يكون بين -90 و90.");

            if (location.Longitude is < -180 or > 180)
                throw new ArgumentOutOfRangeException(nameof(location.Longitude), "خط الطول يجب أن يكون بين -180 و180.");
        }
    }
}