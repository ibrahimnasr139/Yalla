using Application.Contracts.Abstractions;
using Application.Contracts.ExternalServices.GooglePlaces;
using Application.Contracts.ExternalServices.GooglePlaces.Dtos.Common;
using Application.Contracts.ExternalServices.GooglePlaces.Dtos.NearbySearch;
using Application.Contracts.ExternalServices.GooglePlaces.Dtos.TextSearch;
using Application.Contracts.ExternalServices.GoogleRoutes;
using Application.Contracts.ExternalServices.GoogleRoutes.Dtos;
using Application.Features.Restaurant.Dtos;
using Microsoft.AspNetCore.Identity;
using System.Globalization;
using System.Text;

namespace Application.Features.Stores.Queries.GetStores
{
    internal sealed class GetStoresQueryHandler
        : IRequestHandler<GetStoresQuery, OneOf<PlacesDto, Error>>
    {
        private const int SearchRadius = 10_000;
        private const int GooglePageSize = 20;
        private const int MaxTextSearchPages = 3;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGooglePlacesService _googlePlacesService;
        private readonly IGoogleRoutesService _googleRoutesService;
        private readonly IDeliveryFeeCalculator _deliveryFeeCalculator;
        private readonly IGooglePlacePhotosService _googlePlacePhotosService;
        private readonly ICurrentUser _currentUser;
        public GetStoresQueryHandler(UserManager<ApplicationUser> userManager, IGooglePlacesService googlePlacesService,
            IGoogleRoutesService googleRoutesService, IDeliveryFeeCalculator deliveryFeeCalculator,
            IGooglePlacePhotosService googlePlacePhotosService, ICurrentUser currentUser)
        {
            _userManager = userManager;
            _googlePlacesService = googlePlacesService;
            _googleRoutesService = googleRoutesService;
            _deliveryFeeCalculator = deliveryFeeCalculator;
            _googlePlacePhotosService = googlePlacePhotosService;
            _currentUser = currentUser;
        }

        public async Task<OneOf<PlacesDto, Error>> Handle(GetStoresQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            if (!IsValidLocation(request.Lat, request.Lang))
                return StoreErrors.InvalidLocation;

            if (!IsValidSort(request.Sort))
                return StoreErrors.InvalidSort;

            if (request.Limit is < 1 or > 20)
                return StoreErrors.InvalidLimit;

            if (!TryDecodeCursor(request.Cursor, out var offset))
                return StoreErrors.InvalidCursor;

            return await GetStoresAsync(request, request.Category ?? GooglePlaceType.RESTAURANT, offset, cancellationToken);
        }
        private async Task<PlacesDto> GetStoresAsync(GetStoresQuery request, GooglePlaceType category, int offset, CancellationToken cancellationToken)
        {
            var places = await SearchPlacesAsync(request, category, cancellationToken);

            if (places.Count == 0)
                return new PlacesDto([], null);

            var validPlaces = places
                .Where(place => place.Location is not null)
                .Where(place => place.Location!.Latitude is >= -90 and <= 90 && place.Location.Longitude is >= -180 and <= 180)
                .Where(place => MatchesCategory(place, category))
                .DistinctBy(place => place.Id)
                .ToList();

            if (validPlaces.Count == 0)
                return new PlacesDto([], null);

            var routeRequest = new RouteMatrixRequest
            {
                Origin = new RouteLocation(request.Lat, request.Lang),
                Destinations = validPlaces.Select(place => new RouteLocation
                (
                    place.Location!.Latitude,
                    place.Location.Longitude
                )).ToList(),
                TravelMode = "DRIVE",
                RoutingPreference = "TRAFFIC_AWARE"
            };

            var routes = await _googleRoutesService.ComputeRouteMatrixAsync(routeRequest, cancellationToken);
            var routeByDestination = routes
                .Where(route => route.Condition == "ROUTE_EXISTS")
                .GroupBy(route => route.DestinationIndex)
                .ToDictionary(group => group.Key, group => group.First());


            var items = new List<PlaceDto>();

            for (var i = 0; i < validPlaces.Count; i++)
            {
                if (!routeByDestination.TryGetValue(i, out var route))
                    continue;

                var place = validPlaces[i];
                var distance = route.DistanceMeters;
                if (distance is null)
                    continue;

                if (!_deliveryFeeCalculator.IsWithinDeliveryRange(distance.Value))
                    continue;

                var durationSeconds = ParseDuration(route.Duration);
                if (durationSeconds is null)
                    continue;

                var durationMinutes = (int)Math.Ceiling(durationSeconds.Value / 60d);
                var isOpen = place.CurrentOpeningHours?.OpenNow;
                if (request.Open.HasValue && isOpen != request.Open.Value)
                    continue;

                const bool freeDelivery = false;
                if (request.FreeDelivery.HasValue && freeDelivery != request.FreeDelivery.Value)
                    continue;

                var deliveryFee = _deliveryFeeCalculator.Calculate(distance.Value) * 100m;

                string? imageUrl = null;

                var photoName = place.Photos?
                    .FirstOrDefault(photo => !string.IsNullOrWhiteSpace(photo.Name))
                    ?.Name;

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

                items.Add(new PlaceDto
                {
                    Id = place.Id,
                    Name = place.DisplayName?.Text ?? string.Empty,
                    Category = GetCategoryName(category),
                    Cuisine = null,
                    Rating = place.Rating,
                    RatingCount = place.UserRatingCount,
                    ImageUrl = imageUrl,
                    IsOpen = isOpen,
                    Badge = null,
                    DistanceMeters = distance,
                    EtaMin = durationMinutes,
                    EtaMax = durationMinutes + 5,
                    DeliveryFee = deliveryFee,
                    FreeDelivery = freeDelivery
                });
            }

            var sortedItems = SortItems(items, request.Sort);
            var totalCount = sortedItems.Count;

            if (offset >= totalCount)
                return new PlacesDto([], null);

            var pageItems = sortedItems
                .Skip(offset)
                .Take(request.Limit)
                .ToList();

            var nextOffset = offset + pageItems.Count;

            var nextCursor = nextOffset < totalCount
                ? EncodeCursor(nextOffset)
                : null;

            return new PlacesDto(pageItems, nextCursor);
        }
        private async Task<List<GooglePlaceDto>> SearchPlacesAsync(GetStoresQuery request, GooglePlaceType category, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(request.Q))
            {
                var allPlaces = new List<GooglePlaceDto>();
                string? googlePageToken = null;

                for (var page = 0; page < MaxTextSearchPages; page++)
                {
                    var textRequest = new TextSearchRequest
                    {
                        TextQuery = request.Q.Trim(),
                        PageSize = GooglePageSize,
                        PageToken = googlePageToken,
                        Latitude = request.Lat,
                        Longitude = request.Lang,
                        Radius = SearchRadius
                    };

                    var response = await _googlePlacesService.SearchTextAsync(textRequest, cancellationToken);
                    allPlaces.AddRange(response.Places ?? []);
                    googlePageToken = response.NextPageToken;

                    if (string.IsNullOrWhiteSpace(googlePageToken))
                        break;
                }

                return allPlaces.DistinctBy(place => place.Id).ToList();
            }
            var nearbyRequest = new NearbySearchRequest(request.Lat, request.Lang, category);
            var nearbyResponse = await _googlePlacesService.SearchNearbyAsync(nearbyRequest, cancellationToken);
            return nearbyResponse.Places ?? [];
        }
        private static bool MatchesCategory(GooglePlaceDto place, GooglePlaceType category)
        {
            var expectedType = GetGooglePlaceType(category);
            return place.Types?.Contains(expectedType, StringComparer.OrdinalIgnoreCase) == true ||
                string.Equals(place.PrimaryType, expectedType, StringComparison.OrdinalIgnoreCase);
        }
        private static string GetGooglePlaceType(GooglePlaceType category)
        {
            return category switch
            {
                GooglePlaceType.RESTAURANT => "restaurant",
                GooglePlaceType.SUPERMARKET => "supermarket",
                GooglePlaceType.PHARMACY => "pharmacy",
                GooglePlaceType.BAKERY => "bakery",
                GooglePlaceType.PRODUCE => "produce",
                _ => throw new ArgumentOutOfRangeException(nameof(category))
            };
        }
        private static string GetCategoryName(GooglePlaceType category)
        {
            return category switch
            {
                GooglePlaceType.RESTAURANT => "restaurants",
                GooglePlaceType.SUPERMARKET => "supermarkets",
                GooglePlaceType.PHARMACY => "pharmacies",
                GooglePlaceType.BAKERY => "bakeries",
                GooglePlaceType.PRODUCE => "produce",
                _ => category.ToString().ToLowerInvariant()
            };
        }
        private static List<PlaceDto> SortItems(List<PlaceDto> items, string sort)
        {
            return sort.ToLowerInvariant() switch
            {
                "rating" => items
                    .OrderByDescending(item => item.Rating ?? 0)
                    .ThenByDescending(item => item.RatingCount ?? 0)
                    .ToList(),

                "eta" => items
                    .OrderBy(item => item.EtaMin)
                    .ToList(),

                _ => items
                    .OrderBy(item => item.DistanceMeters)
                    .ToList()
            };
        }
        private static double? ParseDuration(string? duration)
        {
            if (string.IsNullOrWhiteSpace(duration))
                return null;

            duration = duration.TrimEnd('s');
            return double.TryParse(duration, NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds)
                ? seconds
                : null;
        }
        private static bool IsValidLocation(double lat, double lng)
        {
            return double.IsFinite(lat) && double.IsFinite(lng) && lat is >= -90 and <= 90 && lng is >= -180 and <= 180;
        }
        private static bool IsValidSort(string? sort)
        {
            return sort?.ToLowerInvariant() is "distance" or "rating" or "eta";
        }
        private static string EncodeCursor(int offset)
        {
            var value = Encoding.UTF8.GetBytes(offset.ToString(CultureInfo.InvariantCulture));
            return Convert.ToBase64String(value);
        }
        private static bool TryDecodeCursor(string? cursor, out int offset)
        {
            offset = 0;
            if (string.IsNullOrWhiteSpace(cursor))
                return true;

            try
            {
                var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(cursor));
                return int.TryParse(decoded, NumberStyles.None, CultureInfo.InvariantCulture, out offset) && offset >= 0;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}