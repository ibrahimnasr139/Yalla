//using Application.Contracts.Abstractions;
//using Application.Contracts.ExternalServices.Google.Places;
//using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;
//using Application.Contracts.ExternalServices.Google.Places.Dtos.NearbySearch;
//using Application.Contracts.ExternalServices.Google.Places.Dtos.TextSearch;
//using Application.Contracts.ExternalServices.Google.Routes;
//using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;
//using Application.Features.Restaurant.Dtos;
//using Application.Helpers;
//using Microsoft.AspNetCore.Identity;
//using System.Globalization;
//using System.Text;

//namespace Application.Features.Stores.Queries.GetStores
//{
//    internal sealed class GetStoresQueryHandler : IRequestHandler<GetStoresQuery, OneOf<PlacesDto, Error>>
//    {
//        private const int SearchRadius = 10_000;
//        private const int GooglePageSize = 20;
//        private const int MaxTextSearchPages = 3;
//        private const int DefaultLimit = 20;
//        private const int MaxPhotoConcurrency = 5;

//        private readonly IGooglePlacePhotosService _googlePlacePhotosService;
//        private readonly IFareCalculator _fareCalculator;
//        private readonly UserManager<ApplicationUser> _userManager;
//        private readonly IGooglePlacesService _googlePlacesService;
//        private readonly IGoogleRoutesService _googleRoutesService;
//        private readonly ICurrentUser _currentUser;
//        private readonly IETACalculator _etaCalculator;
//        public GetStoresQueryHandler(UserManager<ApplicationUser> userManager, IGooglePlacesService googlePlacesService,
//            IGoogleRoutesService googleRoutesService, IFareCalculator fareCalculator,
//            IGooglePlacePhotosService googlePlacePhotosService, ICurrentUser currentUser, IETACalculator etaCalculator)
//        {
//            _googlePlacePhotosService = googlePlacePhotosService;
//            _fareCalculator = fareCalculator;
//            _googlePlacesService = googlePlacesService;
//            _googleRoutesService = googleRoutesService;
//            _etaCalculator = etaCalculator;
//            _userManager = userManager;
//            _currentUser = currentUser;
//        }

//        public async Task<OneOf<PlacesDto, Error>> Handle(GetStoresQuery request, CancellationToken cancellationToken)
//        {
//            var userId = _currentUser.UserId;
//            if (userId is null)
//                return UserErrors.Unauthorized;

//            var user = await _userManager.FindByIdAsync(userId);
//            if (user is null)
//                return UserErrors.UserNotFound;

//            if (!user.IsActive)
//                return UserErrors.AccountDisabled;

//            if (!ValidLocationHelper.IsValidLocation(request.Lat, request.Lng))
//                return StoreErrors.InvalidLocation;

//            if (!IsValidSort(request.Sort))
//                return StoreErrors.InvalidSort;

//            var limit = request.Limit ?? DefaultLimit;
//            if (limit is < 1 or > 20)
//                return StoreErrors.InvalidLimit;

//            if (!TryDecodeCursor(request.Cursor, out var offset))
//                return StoreErrors.InvalidCursor;

//            return await GetStoresAsync(request, request.Category ?? GooglePlaceType.RESTAURANT, offset, limit, cancellationToken);
//        }

//        private async Task<PlacesDto> GetStoresAsync(GetStoresQuery request, GooglePlaceType category, int offset, int limit, CancellationToken cancellationToken)
//        {
//            var places = await SearchPlacesAsync(request, category, cancellationToken);
//            if (places.Count == 0)
//                return new PlacesDto([], null);

//            var validPlaces = places
//                .Where(place => !string.IsNullOrWhiteSpace(place.Id))
//                .Where(place => place.Location is not null)
//                .Where(place => ValidLocationHelper.IsValidLocation(place.Location!.Latitude, place.Location.Longitude))
//                //.Where(place => MatchesCategory(place, category))
//                .DistinctBy(place => place.Id)
//                .ToList();

//            if (validPlaces.Count == 0)
//                return new PlacesDto([], null);

//            var routeRequest = new RouteMatrixRequest
//            {
//                Origin = new RouteLocation(request.Lat, request.Lng),
//                Destinations = validPlaces
//                    .Select(place => new RouteLocation(place.Location!.Latitude, place.Location.Longitude))
//                    .ToList(),
//                TravelMode = "DRIVE",
//                RoutingPreference = "TRAFFIC_AWARE"
//            };

//            var routes = await _googleRoutesService.ComputeRouteMatrixAsync(routeRequest, cancellationToken);

//            var routeByDestination = routes
//                .Where(route => route.Condition == "ROUTE_EXISTS")
//                .GroupBy(route => route.DestinationIndex)
//                .ToDictionary(group => group.Key, group => group.First());

//            var candidates = new List<PlaceCandidate>();
//            for (var i = 0; i < validPlaces.Count; i++)
//            {
//                if (!routeByDestination.TryGetValue(i, out var route))
//                    continue;

//                var distance = route.DistanceMeters;
//                if (distance is null)
//                    continue;

//                if (!_fareCalculator.IsWithinDeliveryRange(distance.Value))
//                    continue;

//                if (!GoogleDurationHelper.TryParse(route.Duration, out var durationSeconds))
//                    continue;

//                var isOpen = validPlaces[i].CurrentOpeningHours?.OpenNow;
//                if (request.Open.HasValue && isOpen != request.Open.Value)
//                    continue;

//                const bool freeDelivery = false;
//                if (request.FreeDelivery.HasValue && freeDelivery != request.FreeDelivery.Value)
//                    continue;

//                var (etaMin, etaMax) = _etaCalculator.Calculate(durationSeconds);
//                var deliveryFeePiastres = _fareCalculator.CalculateDeliveryFare(distance.Value);

//                candidates.Add(new PlaceCandidate
//                (
//                    validPlaces[i],
//                    distance.Value,
//                    etaMin,
//                    etaMax,
//                    isOpen,
//                    deliveryFeePiastres)
//                );
//            }

//            if (candidates.Count == 0)
//                return new PlacesDto([], null);

//            var items = candidates
//                .Select(candidate => new PlaceDto
//                {
//                    Id = candidate.Place.Id,
//                    Name = candidate.Place.DisplayName?.Text ?? string.Empty,
//                    Category = category.ToString().ToLowerInvariant(),
//                    Cuisine = null,
//                    Rating = candidate.Place.Rating,
//                    RatingCount = candidate.Place.UserRatingCount,
//                    ImageUrl = null,
//                    IsOpen = candidate.IsOpen,
//                    Badge = null,
//                    DistanceMeters = candidate.DistanceMeters,
//                    EtaMin = candidate.EtaMin,
//                    EtaMax = candidate.EtaMax,
//                    DeliveryFee = candidate.DeliveryFeePiastres,
//                    FreeDelivery = false
//                })
//                .ToList();

//            var sortedItems = SortItems(items, request.Sort);
//            var totalCount = sortedItems.Count;
//            if (offset >= totalCount)
//                return new PlacesDto([], null);

//            var pageItems = sortedItems
//                .Skip(offset)
//                .Take(limit)
//                .ToList();

//            var pageCandidates = candidates
//                .Where(candidate => pageItems.Any(item => item.Id == candidate.Place.Id))
//                .ToList();

//            var photoUrls = await GetPhotoUrlsAsync(pageCandidates, cancellationToken);

//            var photoUrlsByPlaceId = pageCandidates
//                .Select((candidate, index) => new
//                {
//                    candidate.Place.Id,
//                    ImageUrl = photoUrls[index]
//                })
//                .ToDictionary(item => item.Id, item => item.ImageUrl);

//            foreach (var item in pageItems)
//            {
//                if (photoUrlsByPlaceId.TryGetValue(item.Id, out var imageUrl))
//                    item.ImageUrl = imageUrl;
//            }

//            var nextOffset = offset + pageItems.Count;
//            var nextCursor = nextOffset < totalCount
//                ? EncodeCursor(nextOffset)
//                : null;

//            return new PlacesDto(pageItems, nextCursor);
//        }

//        private async Task<List<GooglePlaceDto>> SearchPlacesAsync(GetStoresQuery request, GooglePlaceType category, CancellationToken cancellationToken)
//        {
//            if (!string.IsNullOrWhiteSpace(request.Q))
//            {
//                var allPlaces = new List<GooglePlaceDto>();
//                string? googlePageToken = null;

//                for (var page = 0; page < MaxTextSearchPages; page++)
//                {
//                    var textRequest = new TextSearchRequest
//                    {
//                        TextQuery = request.Q.Trim(),
//                        PageSize = GooglePageSize,
//                        PageToken = googlePageToken,
//                        Latitude = request.Lat,
//                        Longitude = request.Lng,
//                        Radius = SearchRadius
//                    };

//                    var response = await _googlePlacesService.SearchTextAsync(textRequest, cancellationToken);
//                    allPlaces.AddRange(response.Places ?? []);
//                    googlePageToken = response.NextPageToken;
//                    if (string.IsNullOrWhiteSpace(googlePageToken))
//                        break;
//                }
//                return allPlaces.DistinctBy(place => place.Id).ToList();
//            }

//            var nearbyRequest = new NearbySearchRequest(request.Lat, request.Lng, category);
//            var nearbyResponse = await _googlePlacesService.SearchNearbyAsync(nearbyRequest, cancellationToken);
//            return nearbyResponse.Places ?? [];
//        }

//        private async Task<List<string?>> GetPhotoUrlsAsync(List<PlaceCandidate> candidates, CancellationToken cancellationToken)
//        {
//            using var semaphore = new SemaphoreSlim(MaxPhotoConcurrency);

//            var tasks = candidates.Select(async candidate =>
//            {
//                var photoName = candidate.Place.Photos?
//                    .FirstOrDefault(photo => !string.IsNullOrWhiteSpace(photo.Name))?.Name;

//                if (string.IsNullOrWhiteSpace(photoName))
//                    return null;

//                await semaphore.WaitAsync(cancellationToken);

//                try
//                {
//                    return await _googlePlacePhotosService.GetPhotoUriAsync(photoName, cancellationToken);
//                }
//                catch (HttpRequestException)
//                {
//                    return null;
//                }
//                finally
//                {
//                    semaphore.Release();
//                }
//            });

//            return (await Task.WhenAll(tasks)).ToList();
//        }
//        private sealed record PlaceCandidate(GooglePlaceDto Place, int DistanceMeters, int EtaMin, int EtaMax, bool? IsOpen, int DeliveryFeePiastres);
//        private static List<PlaceDto> SortItems(List<PlaceDto> items, string sort)
//        {
//            return sort.ToLowerInvariant() switch
//            {
//                "rating" => items
//                    .OrderByDescending(item => item.Rating ?? 0)
//                    .ThenByDescending(item => item.RatingCount ?? 0)
//                    .ToList(),

//                "eta" => items
//                    .OrderBy(item => item.EtaMin)
//                    .ThenBy(item => item.DistanceMeters)
//                    .ToList(),

//                _ => items
//                    .OrderBy(item => item.DistanceMeters)
//                    .ToList()
//            };
//        }
//        private static bool IsValidSort(string? sort)
//        {
//            return sort?.ToLowerInvariant() is "distance" or "rating" or "eta";
//        }
//        private static string EncodeCursor(int offset)
//        {
//            var value = Encoding.UTF8.GetBytes(
//                offset.ToString(CultureInfo.InvariantCulture));

//            return Convert.ToBase64String(value);
//        }
//        private static bool TryDecodeCursor(string? cursor, out int offset)
//        {
//            offset = 0;

//            if (string.IsNullOrWhiteSpace(cursor))
//                return true;

//            try
//            {
//                var decoded = Encoding.UTF8.GetString(
//                    Convert.FromBase64String(cursor));

//                return int.TryParse(
//                    decoded,
//                    NumberStyles.None,
//                    CultureInfo.InvariantCulture,
//                    out offset)
//                    && offset >= 0;
//            }
//            catch (FormatException)
//            {
//                return false;
//            }
//        }
//    }
//}


using Application.Contracts.Abstractions;
using Application.Contracts.ExternalServices.Google.Places;
using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;
using Application.Contracts.ExternalServices.Google.Places.Dtos.NearbySearch;
using Application.Contracts.ExternalServices.Google.Places.Dtos.TextSearch;
using Application.Features.Restaurant.Dtos;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;
using System.Globalization;
using System.Text;

namespace Application.Features.Stores.Queries.GetStores
{
    internal sealed class GetStoresQueryHandler : IRequestHandler<GetStoresQuery, OneOf<PlacesDto, Error>>
    {
        private const int SearchRadius = 10_000;
        private const int GooglePageSize = 20;
        private const int MaxTextSearchPages = 3;
        private const int DefaultLimit = 20;
        private const int MaxPhotoConcurrency = 5;

        private readonly IGooglePlacePhotosService _googlePlacePhotosService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGooglePlacesService _googlePlacesService;
        private readonly ICurrentUser _currentUser;
        private readonly IFareCalculator _fareCalculator;

        public GetStoresQueryHandler(UserManager<ApplicationUser> userManager, IGooglePlacesService googlePlacesService,
            IGooglePlacePhotosService googlePlacePhotosService, ICurrentUser currentUser, IFareCalculator fareCalculator)
        {
            _googlePlacePhotosService = googlePlacePhotosService;
            _googlePlacesService = googlePlacesService;
            _userManager = userManager;
            _currentUser = currentUser;
            _fareCalculator = fareCalculator;
        }

        public async Task<OneOf<PlacesDto, Error>> Handle(
            GetStoresQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            if (!ValidLocationHelper.IsValidLocation(
                request.Lat,
                request.Lng))
            {
                return StoreErrors.InvalidLocation;
            }

            if (!IsValidSort(request.Sort))
                return StoreErrors.InvalidSort;

            var limit = request.Limit ?? DefaultLimit;

            if (limit is < 1 or > 20)
                return StoreErrors.InvalidLimit;

            if (!TryDecodeCursor(request.Cursor, out var offset))
                return StoreErrors.InvalidCursor;

            return await GetStoresAsync(request, request.Category ?? GooglePlaceType.RESTAURANT, offset, limit, cancellationToken);
        }

        private async Task<PlacesDto> GetStoresAsync(GetStoresQuery request, GooglePlaceType category, int offset, int limit, CancellationToken cancellationToken)
        {
            var places = await SearchPlacesAsync(request, category, cancellationToken);

            if (places.Count == 0)
                return new PlacesDto([], null);

            var candidates = places
                .Where(place => !string.IsNullOrWhiteSpace(place.Id))
                .Where(place => place.Location is not null)
                .Where(place => ValidLocationHelper.IsValidLocation(
                    place.Location!.Latitude,
                    place.Location.Longitude))
                .DistinctBy(place => place.Id)
                .Select(place =>
                {
                    var distance = HaversineDistanceHelper.CalculateDistanceMeters(request.Lat, request.Lng, place.Location!.Latitude, place.Location.Longitude);

                    return new PlaceCandidate(
                        place,
                        distance,
                        place.CurrentOpeningHours?.OpenNow);
                })
                .Where(candidate => _fareCalculator.IsWithinDeliveryRange((int)Math.Round(candidate.DistanceMeters)))
                .Where(candidate => !request.Open.HasValue || candidate.IsOpen == request.Open.Value)
                .ToList();

            if (candidates.Count == 0)
                return new PlacesDto([], null);

            const bool freeDelivery = false;

            if (request.FreeDelivery.HasValue &&
                request.FreeDelivery.Value != freeDelivery)
            {
                return new PlacesDto([], null);
            }

            var items = candidates
                .Select(candidate => new PlaceDto
                {
                    Id = candidate.Place.Id,
                    Name = candidate.Place.DisplayName?.Text ?? string.Empty,
                    Category = category.ToString().ToLowerInvariant(),
                    Cuisine = null,
                    Rating = candidate.Place.Rating,
                    RatingCount = candidate.Place.UserRatingCount,
                    ImageUrl = null,
                    IsOpen = candidate.IsOpen,
                    Badge = null,
                    DistanceMeters = candidate.DistanceMeters,
                })
                .ToList();

            var sortedItems = SortItems(items, request.Sort);

            var totalCount = sortedItems.Count;

            if (offset >= totalCount)
                return new PlacesDto([], null);

            var pageItems = sortedItems
                .Skip(offset)
                .Take(limit)
                .ToList();

            var pageCandidates = candidates
                .Where(candidate => pageItems.Any(item => item.Id == candidate.Place.Id))
                .ToList();

            var photoUrls = await GetPhotoUrlsAsync(pageCandidates, cancellationToken);

            var photoUrlsByPlaceId = pageCandidates
                .Select((candidate, index) => new
                {
                    candidate.Place.Id,
                    ImageUrl = photoUrls[index]
                })
                .ToDictionary(item => item.Id, item => item.ImageUrl);

            foreach (var item in pageItems)
            {
                if (photoUrlsByPlaceId.TryGetValue(item.Id, out var imageUrl))
                {
                    item.ImageUrl = imageUrl;
                }
            }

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
                        Longitude = request.Lng,
                        Radius = SearchRadius
                    };

                    var response = await _googlePlacesService.SearchTextAsync(textRequest, cancellationToken);

                    allPlaces.AddRange(response.Places ?? []);

                    googlePageToken = response.NextPageToken;

                    if (string.IsNullOrWhiteSpace(googlePageToken))
                        break;
                }

                return allPlaces
                    .DistinctBy(place => place.Id)
                    .ToList();
            }

            var nearbyRequest = new NearbySearchRequest(request.Lat, request.Lng, category);

            var nearbyResponse = await _googlePlacesService.SearchNearbyAsync(nearbyRequest, cancellationToken);

            return nearbyResponse.Places ?? [];
        }

        private async Task<List<string?>> GetPhotoUrlsAsync(List<PlaceCandidate> candidates, CancellationToken cancellationToken)
        {
            using var semaphore = new SemaphoreSlim(MaxPhotoConcurrency);

            var tasks = candidates.Select(async candidate =>
            {
                var photoName = candidate.Place.Photos?
                    .FirstOrDefault(photo => !string.IsNullOrWhiteSpace(photo.Name))?.Name;

                if (string.IsNullOrWhiteSpace(photoName))
                    return null;

                await semaphore.WaitAsync(cancellationToken);

                try
                {
                    return await _googlePlacePhotosService.GetPhotoUriAsync(photoName, cancellationToken);
                }
                catch (HttpRequestException)
                {
                    return null;
                }
                finally
                {
                    semaphore.Release();
                }
            });

            return (await Task.WhenAll(tasks)).ToList();
        }
        private sealed record PlaceCandidate(GooglePlaceDto Place, double DistanceMeters, bool? IsOpen);
        private static List<PlaceDto> SortItems(List<PlaceDto> items, string sort)
        {
            return sort.ToLowerInvariant() switch
            {
                "rating" => items
                    .OrderByDescending(item => item.Rating ?? 0)
                    .ThenByDescending(item => item.RatingCount ?? 0)
                    .ToList(),

                _ => items
                    .OrderBy(item => item.DistanceMeters)
                    .ToList()
            };
        }
        private static bool IsValidSort(string? sort)
        {
            return sort?.ToLowerInvariant() is "distance" or "rating";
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
                var decoded = Encoding.UTF8.GetString(
                    Convert.FromBase64String(cursor));

                return int.TryParse(decoded, NumberStyles.None, CultureInfo.InvariantCulture, out offset) && offset >= 0;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
