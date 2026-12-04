using Application.Contracts.Abstractions;
using Application.Contracts.ExternalServices.Google.Places;
using Application.Contracts.ExternalServices.Google.Routes;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRoute;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;
using Application.Features.Orders.Dtos;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;
using System.Globalization;

namespace Application.Features.Orders.Queries.GetStoreQuote
{
    internal sealed class GetStoreQuoteQueryHandler : IRequestHandler<GetStoreQuoteQuery, OneOf<StoreQuoteDto, Error>>
    {
        private readonly ICurrentUser _currentUser;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGooglePlacesService _googlePlacesService;
        private readonly IGoogleRoutesService _googleRoutesService;
        private readonly IDeliveryFeeCalculator _deliveryFeeCalculator;
        private readonly IETACalculator _etaCalculator;

        public GetStoreQuoteQueryHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            IGooglePlacesService googlePlacesService, IGoogleRoutesService googleRoutesService,
            IDeliveryFeeCalculator deliveryFeeCalculator, IETACalculator eTACalculator)
        {
            _currentUser = currentUser;
            _userManager = userManager;
            _googlePlacesService = googlePlacesService;
            _googleRoutesService = googleRoutesService;
            _deliveryFeeCalculator = deliveryFeeCalculator;
            _etaCalculator = eTACalculator;
        }
        public async Task<OneOf<StoreQuoteDto, Error>> Handle(GetStoreQuoteQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            double pickupLat;
            double pickupLng;
            var hasStoreId = !string.IsNullOrWhiteSpace(request.StoreId);
            var hasPickupLat = request.PickupLat.HasValue;
            var hasPickupLng = request.PickupLng.HasValue;

            if (hasStoreId)
            {
                if (hasPickupLat || hasPickupLng)
                    return StoreErrors.InvalidLocation;

                var placeDetails = await _googlePlacesService.GetPlaceDetailsAsync(request.StoreId!, null, cancellationToken);
                if (placeDetails?.Location is null)
                    return StoreErrors.InvalidLocation;

                pickupLat = placeDetails.Location.Latitude;
                pickupLng = placeDetails.Location.Longitude;
            }
            else
            {
                if (!hasPickupLat || !hasPickupLng)
                    return StoreErrors.InvalidLocation;

                pickupLat = request.PickupLat!.Value;
                pickupLng = request.PickupLng!.Value;
            }

            if (!ValidLocationHelper.IsValidLocation(pickupLat, pickupLng) ||
                !ValidLocationHelper.IsValidLocation(request.DestLat, request.DestLng))
                return StoreErrors.InvalidLocation;

            var routeRequest = new ComputeRouteRequest
            {
                Origin = new RouteLocation(pickupLat, pickupLng),
                Destination = new RouteLocation(request.DestLat, request.DestLng)
            };

            var routeResponse = await _googleRoutesService.ComputeRouteAsync(routeRequest, cancellationToken);
            var route = routeResponse.Routes.FirstOrDefault();
            if (route is null)
                return OrderErrors.RouteNotFound;

            if (!_deliveryFeeCalculator.IsWithinDeliveryRange(route.DistanceMeters))
                return OrderErrors.DistanceExceeded;

            if (!TryParseGoogleDuration(route.Duration, out var durationSeconds))
                return OrderErrors.InvalidRouteDuration;

            var (etaMin, etaMax) = _etaCalculator.Calculate(durationSeconds);
            var deliveryFee = _deliveryFeeCalculator.Calculate(route.DistanceMeters);

            return new StoreQuoteDto
            {
                DeliveryFeePiastres = deliveryFee,
                FreeDelivery = false,
                EtaMin = etaMin,
                EtaMax = etaMax,
                DistanceMeters = route.DistanceMeters
            };
        }
        private static bool TryParseGoogleDuration(string duration, out int seconds)
        {
            seconds = 0;
            if (string.IsNullOrWhiteSpace(duration) || !duration.EndsWith('s'))
                return false;

            var numericPart = duration[..^1];

            if (!double.TryParse(numericPart, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
                return false;

            if (!double.IsFinite(value) || value < 0 || value > int.MaxValue)
                return false;

            seconds = (int)Math.Ceiling(value);

            return true;
        }
    }
}