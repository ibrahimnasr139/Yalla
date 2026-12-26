using Application.Contracts.ExternalServices.Google.Routes;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRoute;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Infrastructure.Services.ExternalServices.Google.Routes
{
    internal sealed class GoogleRoutesService : IGoogleRoutesService
    {
        private const string ComputeRouteMatrixEndpoint = "distanceMatrix/v2:computeRouteMatrix";
        private const string FieldMask = "originIndex,destinationIndex,status,condition,distanceMeters,duration";
        private const string ComputeRoutesEndpoint = "directions/v2:computeRoutes";
        private const string ComputeRoutesFieldMask = "routes.distanceMeters,routes.duration,routes.polyline.encodedPolyline";
        private const int MaxRouteElements = 625;
        private readonly HttpClient _httpClient;
        private readonly GoogleOptions _options;
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
        public GoogleRoutesService(HttpClient httpClient, IOptions<GoogleOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _httpClient.BaseAddress = new Uri(_options.RoutesBaseUrl);
        }
        public async Task<IReadOnlyList<RouteMatrixElementResponse>> ComputeRouteMatrixAsync(RouteMatrixRequest request, CancellationToken cancellationToken)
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
            var result = await response.Content.ReadFromJsonAsync<List<RouteMatrixElementResponse>>(JsonOptions, cancellationToken);
            return result ?? [];
        }
        public async Task<IReadOnlyList<RouteMatrixElementResponse>> ComputeRouteMatrixAsync(RouteMatrixMultipleOriginsRequest request, CancellationToken cancellationToken)
        {
            ValidateMultipleOriginsRequest(request);

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, ComputeRouteMatrixEndpoint);

            httpRequest.Headers.Add("X-Goog-Api-Key", _options.ApiKey);
            httpRequest.Headers.Add("X-Goog-FieldMask", FieldMask);

            httpRequest.Content = JsonContent.Create(
                new
                {
                    origins = request.Origins.Select(origin => new
                    {
                        waypoint = new
                        {
                            location = new
                            {
                                latLng = new
                                {
                                    latitude = origin.Latitude,
                                    longitude = origin.Longitude
                                }
                            }
                        }
                    }),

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
                options: JsonOptions);

            using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<List<RouteMatrixElementResponse>>(JsonOptions, cancellationToken);

            return result ?? [];
        }
        public async Task<ComputeRouteResponse> ComputeRouteAsync(ComputeRouteRequest request, CancellationToken cancellationToken)
        {
            ValidateComputeRouteRequest(request);

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, ComputeRoutesEndpoint);

            httpRequest.Headers.Add("X-Goog-Api-Key", _options.ApiKey);

            httpRequest.Headers.Add("X-Goog-FieldMask", ComputeRoutesFieldMask);

            httpRequest.Content = JsonContent.Create(
                new
                {
                    origin = new
                    {
                        location = new
                        {
                            latLng = new
                            {
                                latitude = request.Origin.Latitude,
                                longitude = request.Origin.Longitude
                            }
                        }
                    },
                    destination = new
                    {
                        location = new
                        {
                            latLng = new
                            {
                                latitude = request.Destination.Latitude,
                                longitude = request.Destination.Longitude
                            }
                        }
                    },
                    travelMode = request.TravelMode,
                    routingPreference = request.RoutingPreference,
                    computeAlternativeRoutes = false,
                    languageCode = "ar",
                    units = "METRIC"
                },
                options: JsonOptions);

            using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ComputeRouteResponse>(JsonOptions, cancellationToken);

            return result ?? new ComputeRouteResponse();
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
        private static void ValidateComputeRouteRequest(ComputeRouteRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            ValidateLocation(request.Origin);
            ValidateLocation(request.Destination);

            if (string.IsNullOrWhiteSpace(request.TravelMode))
                throw new ArgumentException("يجب تحديد وسيلة الانتقال.", nameof(request.TravelMode));

            if (string.IsNullOrWhiteSpace(request.RoutingPreference))
                throw new ArgumentException("يجب تحديد طريقة حساب الطريق.", nameof(request.RoutingPreference));
        }
        private static void ValidateMultipleOriginsRequest(RouteMatrixMultipleOriginsRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);
            ArgumentNullException.ThrowIfNull(request.Origins);
            ArgumentNullException.ThrowIfNull(request.Destinations);

            if (request.Origins.Count == 0)
                throw new ArgumentException("يجب إرسال Origin واحد على الأقل.", nameof(request.Origins));

            if (request.Destinations.Count == 0)
                throw new ArgumentException("يجب إرسال Destination واحدة على الأقل.", nameof(request.Destinations));

            var totalElements = (long)request.Origins.Count * request.Destinations.Count;

            if (totalElements > MaxRouteElements)
                throw new ArgumentOutOfRangeException(nameof(request), "عدد عناصر Route Matrix يتجاوز الحد المسموح به.");

            foreach (var origin in request.Origins)
                ValidateLocation(origin);

            foreach (var destination in request.Destinations)
                ValidateLocation(destination);

            if (string.IsNullOrWhiteSpace(request.TravelMode))
                throw new ArgumentException("يجب تحديد وسيلة الانتقال.", nameof(request.TravelMode));

            if (string.IsNullOrWhiteSpace(request.RoutingPreference))
                throw new ArgumentException("يجب تحديد طريقة حساب الطريق.", nameof(request.RoutingPreference));
        }

    }
}