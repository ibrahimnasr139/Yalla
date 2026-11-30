using Application.Contracts.Abstractions;
using Application.Contracts.ExternalServices.GooglePlaces;
using Application.Contracts.ExternalServices.GooglePlaces.Dtos.NearbySearch;
using Application.Contracts.ExternalServices.GoogleRoutes;
using Application.Contracts.ExternalServices.GoogleRoutes.Dtos;
using Application.Features.Supermarkets.Dtos;
using Microsoft.AspNetCore.Identity;
using System.Globalization;

namespace Application.Features.Supermarkets.Queries.GetNearbySupermarkets
{
    internal sealed class GetNearbySupermarketsQueryHandler : IRequestHandler<GetNearbySupermarketsQuery, OneOf<IEnumerable<NearbySupermarketDto>, Error>>
    {
        private readonly IGooglePlacesService _googlePlacesService;
        private readonly IGoogleRoutesService _googleRoutesService;
        private readonly IGooglePlacePhotosService _googlePlacePhotosService;
        private readonly ICurrentUser _currentUser;
        private readonly HybridCache _hybridCache;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IDeliveryFeeCalculator _deliveryFeeCalculator;
        public GetNearbySupermarketsQueryHandler(IGooglePlacesService googlePlacesService, IGoogleRoutesService googleRoutesService,
            IGooglePlacePhotosService googlePlacePhotosService, ICurrentUser currentUser, HybridCache hybridCache,
            UserManager<ApplicationUser> userManager, IDeliveryFeeCalculator deliveryFeeCalculator)
        {
            _googlePlacesService = googlePlacesService;
            _googleRoutesService = googleRoutesService;
            _googlePlacePhotosService = googlePlacePhotosService;
            _currentUser = currentUser;
            _hybridCache = hybridCache;
            _userManager = userManager;
            _deliveryFeeCalculator = deliveryFeeCalculator;
        }
        public async Task<OneOf<IEnumerable<NearbySupermarketDto>, Error>> Handle(GetNearbySupermarketsQuery request, CancellationToken cancellationToken)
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
        private async Task<List<NearbySupermarketDto>> GetNearbySupermarketsAsync(double latitude, double longitude, CancellationToken cancellationToken)
        {
            var searchRequest = new NearbySearchRequest(latitude, longitude, GooglePlaceType.SUPERMARKET);

            var searchResult = await _googlePlacesService.SearchNearbyAsync(searchRequest, cancellationToken);

            var routePlaces = searchResult.Places
                .Where(place => !string.IsNullOrWhiteSpace(place.Id) && place.Location is not null)
                .ToList();

            var destinations = routePlaces
                .Select(place => new RouteLocation(place.Location!.Latitude, place.Location.Longitude))
                .ToList();

            var places = new List<NearbySupermarketDto>();

            if (destinations.Count == 0)
                return places;

            var routeRequest = new RouteMatrixRequest
            {
                Origin = new RouteLocation(latitude, longitude),
                Destinations = destinations
            };

            var routeResults = await _googleRoutesService.ComputeRouteMatrixAsync(routeRequest, cancellationToken);

            var routesByPlaceId = new Dictionary<string, RouteMatrixElementDto>();

            foreach (var route in routeResults)
            {
                var index = route.DestinationIndex;

                if (index < 0 || index >= routePlaces.Count)
                    continue;

                var placeId = routePlaces[index].Id;
                routesByPlaceId[placeId] = route;
            }

            foreach (var place in searchResult.Places)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (string.IsNullOrWhiteSpace(place.Id) ||
                    string.IsNullOrWhiteSpace(place.DisplayName?.Text))
                    continue;

                if (!routesByPlaceId.TryGetValue(place.Id, out var route))
                    continue;

                if (route.Condition != "ROUTE_EXISTS" ||
                    route.DistanceMeters is not int distanceMeters)
                    continue;

                if (distanceMeters < 0)
                    continue;

                if (!_deliveryFeeCalculator.IsWithinDeliveryRange(distanceMeters))
                    continue;

                var deliveryFee = _deliveryFeeCalculator.Calculate(distanceMeters);

                string? imageUrl = null;

                var photoName = place.Photos?.FirstOrDefault(photo => !string.IsNullOrWhiteSpace(photo.Name))?.Name;

                if (!string.IsNullOrWhiteSpace(photoName))
                {
                    try
                    {
                        imageUrl = await _googlePlacePhotosService.GetPhotoUriAsync(
                            photoName,
                            cancellationToken);
                    }
                    catch (HttpRequestException)
                    {
                        // Photo is optional.
                    }
                }

                var etaMinutes = GetDurationInMinutes(route.Duration);

                places.Add(new NearbySupermarketDto
                {
                    Id = place.Id,
                    Name = place.DisplayName!.Text!,
                    Category = GooglePlaceType.SUPERMARKET.ToString(),
                    Cuisine = null,
                    Rating = place.Rating,
                    RatingCount = place.UserRatingCount,
                    ImageUrl = imageUrl,
                    IsOpen = place.CurrentOpeningHours?.OpenNow,
                    Badge = null,
                    DistanceMeters = distanceMeters,
                    EtaMin = etaMinutes,
                    EtaMax = etaMinutes,
                    DeliveryFee = deliveryFee,
                    FreeDelivery = false
                });
            }

            return places;
        }

        private static int? GetDurationInMinutes(string? duration)
        {
            if (string.IsNullOrWhiteSpace(duration) || !duration.EndsWith('s'))
                return null;

            var secondsText = duration[..^1];

            if (!double.TryParse(secondsText, NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds))
                return null;

            return (int)Math.Ceiling(seconds / 60);
        }
    }
}