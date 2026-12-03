using Application.Contracts.Abstractions;
using Application.Contracts.ExternalServices.Google.Routes;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRoute;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;
using Application.Features.Orders.Dtos;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;
using System.Globalization;

namespace Application.Features.Orders.Queries.GetParcelOrder
{
    internal sealed class GetParcelQueryHandler : IRequestHandler<GetParcelQuery, OneOf<ParcelDto, Error>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUser _currentUser;
        private readonly IGoogleRoutesService _googleRoutesService;
        private readonly IDeliveryFeeCalculator _deliveryFeeCalculator;
        private readonly IVehicleTypeCalculator _vehicleTypeCalculator;
        private readonly IETACalculator _etaCalculator;
        public GetParcelQueryHandler(UserManager<ApplicationUser> userManager, ICurrentUser currentUser,
            IGoogleRoutesService googleRoutesService, IDeliveryFeeCalculator deliveryFeeCalculator,
            IVehicleTypeCalculator vehicleTypeCalculator, IETACalculator etaCalculator)
        {
            _userManager = userManager;
            _currentUser = currentUser;
            _googleRoutesService = googleRoutesService;
            _deliveryFeeCalculator = deliveryFeeCalculator;
            _vehicleTypeCalculator = vehicleTypeCalculator;
            _etaCalculator = etaCalculator;
        }
        public async Task<OneOf<ParcelDto, Error>> Handle(GetParcelQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            if (request.ServiceType != ServiceType.PARCEL)
                return OrderErrors.InvalidServiceType;

            if (request.PackageCount <= 0)
                return OrderErrors.InvalidPackageCount;

            if (!ValidLocationHelper.IsValidLocation(request.PickupLat, request.PickupLng) ||
                !ValidLocationHelper.IsValidLocation(request.DestLat, request.DestLng))
                return StoreErrors.InvalidLocation;

            var routeRequest = new ComputeRouteRequest
            {
                Origin = new RouteLocation(request.PickupLat, request.PickupLng),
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
            var shippingFee = _deliveryFeeCalculator.Calculate(route.DistanceMeters);
            var vehicleType = _vehicleTypeCalculator.Calculate(request.PackageSize, request.PackageCount);

            return new ParcelDto
            {
                ShippingFeePiastres = shippingFee,
                EtaMin = etaMin,
                EtaMax = etaMax,
                DistanceMeters = route.DistanceMeters,
                VehicleType = vehicleType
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

            if (value < 0 || value > int.MaxValue)
                return false;

            seconds = (int)Math.Ceiling(value);
            return true;
        }
    }
}