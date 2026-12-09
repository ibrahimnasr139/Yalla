using Application.Contracts.Abstractions;
using Application.Contracts.ExternalServices.Google.Routes;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRoute;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;
using Application.Features.Orders.Dtos;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;
using System.Globalization;

namespace Application.Features.Orders.Queries.GetParcelOrderQuote
{
    internal sealed class GetParcelQuoteQueryHandler : IRequestHandler<GetParcelQuoteQuery, OneOf<QuoteDto, Error>>
    {
        private readonly IDeliveryFeeCalculator _deliveryFeeCalculator;
        private readonly IVehicleTypeCalculator _vehicleTypeCalculator;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGoogleRoutesService _googleRoutesService;
        private readonly IETACalculator _etaCalculator;
        private readonly ICurrentUser _currentUser;
        public GetParcelQuoteQueryHandler(UserManager<ApplicationUser> userManager, ICurrentUser currentUser,
            IGoogleRoutesService googleRoutesService, IDeliveryFeeCalculator deliveryFeeCalculator,
            IVehicleTypeCalculator vehicleTypeCalculator, IETACalculator etaCalculator)
        {
            _deliveryFeeCalculator = deliveryFeeCalculator;
            _vehicleTypeCalculator = vehicleTypeCalculator;
            _googleRoutesService = googleRoutesService;
            _etaCalculator = etaCalculator;
            _userManager = userManager;
            _currentUser = currentUser;
        }
        public async Task<OneOf<QuoteDto, Error>> Handle(GetParcelQuoteQuery request, CancellationToken cancellationToken)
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

            if (!GoogleDurationHelper.TryParse(route.Duration, out var durationSeconds))
                return OrderErrors.InvalidRouteDuration;

            var (etaMin, etaMax) = _etaCalculator.Calculate(durationSeconds);
            var shippingFee = _deliveryFeeCalculator.Calculate(route.DistanceMeters);
            var vehicleType = _vehicleTypeCalculator.Calculate(request.PackageSize, request.PackageCount);

            return new QuoteDto
            {
                ShippingFeePiastres = shippingFee,
                EtaMin = etaMin,
                EtaMax = etaMax,
                DistanceMeters = route.DistanceMeters,
                VehicleType = vehicleType
            };
        }
    }
}