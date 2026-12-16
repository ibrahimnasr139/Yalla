using Application.Contracts.Abstractions;
using Application.Contracts.ExternalServices.Google.Places;
using Application.Contracts.ExternalServices.Google.Places.Dtos.NearbySearch;
using Application.Contracts.ExternalServices.Google.Routes;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;
using Application.Features.Restaurant.Dtos;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;
using System.Globalization;

namespace Application.Features.Supermarkets.Queries.GetNearbySupermarkets
{
    internal sealed class GetNearbySupermarketsQueryHandler : IRequestHandler<GetNearbySupermarketsQuery, OneOf<IEnumerable<PlaceDto>, Error>>
    {
        private readonly IGooglePlacePhotosService _googlePlacePhotosService;
        private readonly IDeliveryFeeCalculator _deliveryFeeCalculator;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGooglePlacesService _googlePlacesService;
        private readonly IGoogleRoutesService _googleRoutesService;
        private readonly IETACalculator _etaCalculator;
        private readonly ICurrentUser _currentUser;
        private readonly HybridCache _hybridCache;
        public GetNearbySupermarketsQueryHandler(IGooglePlacesService googlePlacesService, IGoogleRoutesService googleRoutesService,
            IGooglePlacePhotosService googlePlacePhotosService, ICurrentUser currentUser, HybridCache hybridCache,
            UserManager<ApplicationUser> userManager, IDeliveryFeeCalculator deliveryFeeCalculator,
            IETACalculator eTACalculator)
        {
            _googlePlacePhotosService = googlePlacePhotosService;
            _deliveryFeeCalculator = deliveryFeeCalculator;
            _googlePlacesService = googlePlacesService;
            _googleRoutesService = googleRoutesService;
            _etaCalculator = eTACalculator;
            _currentUser = currentUser;
            _hybridCache = hybridCache;
            _userManager = userManager;
        }
        public async Task<OneOf<IEnumerable<PlaceDto>, Error>> Handle(GetNearbySupermarketsQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            var latitude = Math.Round(request.Latitude, 4);
            var longitude = Math.Round(request.Longitude, 4);
            var cacheKey = string.Create(CultureInfo.InvariantCulture, $"nearby:supermarkets:v1:{latitude:F4}:{longitude:F4}");
            var supermarkets = await _hybridCache.GetOrCreateAsync
            (
                cacheKey,
                async token => await GetNearbySupermarketsAsync(request.Latitude, request.Longitude, token),
                new HybridCacheEntryOptions
                {
                    Expiration = TimeSpan.FromHours(1),
                },
                cancellationToken: cancellationToken
            );
            return supermarkets;
        }
        private async Task<List<PlaceDto>> GetNearbySupermarketsAsync(double latitude, double longitude, CancellationToken cancellationToken)
        {
            var searchRequest = new NearbySearchRequest(latitude, longitude, GooglePlaceType.SUPERMARKET);
            var searchResult = await _googlePlacesService.SearchNearbyAsync(searchRequest, cancellationToken);

            var routePlaces = searchResult.Places
                .Where(place => !string.IsNullOrWhiteSpace(place.Id) && place.Location is not null)
                .ToList();
            if (routePlaces.Count == 0)
                return [];

            var destinations = routePlaces
                .Select(place => new RouteLocation(place.Location!.Latitude, place.Location.Longitude))
                .ToList();

            var routeRequest = new RouteMatrixRequest
            {
                Origin = new RouteLocation(latitude, longitude),
                Destinations = destinations
            };

            var routeResults = await _googleRoutesService.ComputeRouteMatrixAsync(routeRequest, cancellationToken);
            var routesByPlaceId = new Dictionary<string, RouteMatrixElementResponse>();
            foreach (var route in routeResults)
            {
                var index = route.DestinationIndex;
                if (index < 0 || index >= routePlaces.Count)
                    continue;

                var placeId = routePlaces[index].Id;
                routesByPlaceId[placeId] = route;
            }

            var places = new List<PlaceDto>();
            foreach (var place in routePlaces)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (string.IsNullOrWhiteSpace(place.DisplayName?.Text))
                    continue;

                if (!routesByPlaceId.TryGetValue(place.Id, out var route))
                    continue;

                if (route.Condition != "ROUTE_EXISTS" || route.DistanceMeters is not int distanceMeters || distanceMeters < 0)
                    continue;

                if (!_deliveryFeeCalculator.IsWithinDeliveryRange(distanceMeters))
                    continue;

                if (!GoogleDurationHelper.TryParse(route.Duration, out var durationSeconds))
                    continue;

                var deliveryFee = _deliveryFeeCalculator.Calculate(distanceMeters);
                var (etaMin, etaMax) = _etaCalculator.Calculate(durationSeconds);

                string? imageUrl = null;
                var photoName = place.Photos?.FirstOrDefault(photo => !string.IsNullOrWhiteSpace(photo.Name))?.Name;
                if (!string.IsNullOrWhiteSpace(photoName))
                {
                    try
                    {
                        imageUrl = await _googlePlacePhotosService.GetPhotoUriAsync(photoName, cancellationToken);
                    }
                    catch (HttpRequestException)
                    {
                        // Photo is optional.
                    }
                }

                places.Add(new PlaceDto
                {
                    Id = place.Id,
                    Name = place.DisplayName.Text,
                    Category = GooglePlaceType.SUPERMARKET.ToString().ToLowerInvariant(),
                    Cuisine = null,
                    Rating = place.Rating,
                    RatingCount = place.UserRatingCount,
                    ImageUrl = imageUrl,
                    IsOpen = place.CurrentOpeningHours?.OpenNow,
                    Badge = null,
                    DistanceMeters = distanceMeters,
                    EtaMin = etaMin,
                    EtaMax = etaMax,
                    DeliveryFee = deliveryFee,
                    FreeDelivery = false
                });
            }
            return places;
        }
    }
}