using Application.Contracts.Abstractions;
using Application.Contracts.ExternalServices.GooglePlaces;
using Application.Contracts.ExternalServices.GoogleRoutes;
using Application.Contracts.ExternalServices.GoogleRoutes.Dtos;
using Application.Contracts.Repositories;
using Application.Features.Stores.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Stores.Queries.GetStoreById
{
    internal sealed class GetStoreByIdQueryHandler : IRequestHandler<GetStoreByIdQuery, OneOf<StoreDto, Error>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGooglePlacesService _googlePlacesService;
        private readonly IGoogleRoutesService _googleRoutesService;
        private readonly IDeliveryFeeCalculator _deliveryFeeCalculator;
        private readonly IGooglePlacePhotosService _googlePlacePhotosService;
        private readonly ICurrentUser _currentUser;
        private readonly IRestaurantRepository _restaurantRepository;

        public GetStoreByIdQueryHandler(UserManager<ApplicationUser> userManager, IGooglePlacesService googlePlacesService,
            IGoogleRoutesService googleRoutesService, IDeliveryFeeCalculator deliveryFeeCalculator,
            IGooglePlacePhotosService googlePlacePhotosService, ICurrentUser currentUser, IRestaurantRepository restaurantRepository)
        {
            _userManager = userManager;
            _googlePlacesService = googlePlacesService;
            _googleRoutesService = googleRoutesService;
            _deliveryFeeCalculator = deliveryFeeCalculator;
            _googlePlacePhotosService = googlePlacePhotosService;
            _currentUser = currentUser;
            _restaurantRepository = restaurantRepository;
        }
        public async Task<OneOf<StoreDto, Error>> Handle(GetStoreByIdQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            if (!IsValidLocation(request.Lat, request.Lng))
                return StoreErrors.InvalidLocation;

            var hasMenu = await _restaurantRepository.RestaurantHasMenuAsync(request.StoreId, cancellationToken);

            var place = await _googlePlacesService.GetPlaceDetailsAsync(request.StoreId, cancellationToken);

            string? imageUrl = null;
            var photoName = place.Photos?.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.Name))?.Name;
            if (!string.IsNullOrWhiteSpace(photoName))
            {
                try
                {
                    imageUrl = await _googlePlacePhotosService.GetPhotoUriAsync(photoName, cancellationToken);
                }
                catch (HttpRequestException)
                {
                }
            }
            
            if (place.Location is null)
                return StoreErrors.PlaceLocationNotFound;

            var routeRequest = new RouteMatrixRequest
            {
                Origin = new RouteLocation(request.Lat, request.Lng),
                Destinations = new List<RouteLocation> { new(place.Location.Latitude, place.Location.Longitude) }
            };
            var routes = await _googleRoutesService.ComputeRouteMatrixAsync(routeRequest, cancellationToken);
            if (routes is null)
                return StoreErrors.RouteNotFound;

            var route = routes.FirstOrDefault(r => r.DestinationIndex == 0);
            if (route is null || route.Condition != "ROUTE_EXISTS")
                return StoreErrors.RouteNotFound;

            if (route.DistanceMeters is not int distance || distance < 0)
                return StoreErrors.InvalidLocation;

            int deliveryFeePiastres = 0;
            if (_deliveryFeeCalculator.IsWithinDeliveryRange(distance))
                deliveryFeePiastres = _deliveryFeeCalculator.Calculate(distance);

            var isOpen = place.CurrentOpeningHours?.OpenNow;
            return new StoreDto
            {
                Id = request.StoreId,
                Name = place.DisplayName?.Text!,
                Category = place.PrimaryTypeDisplayName?.Text!,
                Cuisine = string.Empty,
                Rating = place.Rating ?? 0,
                RatingCount = place.UserRatingCount ?? 0,
                ImageUrl = imageUrl ?? string.Empty,
                IsOpen = isOpen ?? false,
                StatusText = isOpen switch
                {
                    true => "مفتوح الآن",
                    false => "مغلق الآن",
                    null => "مواعيد العمل غير متاحة"
                },
                Badge = null,
                Address = place.FormattedAddress ?? string.Empty,
                Location = place.Location is null
                    ? new StoreLocation
                    {
                        Lat = 0,
                        Lng = 0
                    }
                    : new StoreLocation
                    {
                        Lat = place.Location.Latitude,
                        Lng = place.Location.Longitude
                    },
                Phone = place.NationalPhoneNumber ?? place.InternationalPhoneNumber ?? string.Empty,
                DeliveryFeePiastres = deliveryFeePiastres,
                DistanceMeters = distance,
                HasMenu = hasMenu
            };
        }
        private static bool IsValidLocation(double lat, double lng)
        {
            return double.IsFinite(lat) && double.IsFinite(lng) && lat is >= -90 and <= 90 && lng is >= -180 and <= 180;
        }
    }
}