using Application.Contracts.ExternalServices.Google.Routes;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;
using Application.Contracts.Repositories;
using Application.Features.Captains.Dtos;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Captains.Queries.GetOpenOffers
{
    internal sealed class GetOpenOffersQueryHandler : IRequestHandler<GetOpenOffersQuery, OneOf<List<OpenOfferDto>, Error>>
    {
        private readonly IOrderCaptainOfferRepository _orderCaptainOfferRepository;
        private readonly IGoogleRoutesService _googleRoutesService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICaptainRepository _captainRepository;
        private readonly ICurrentUser _currentUser;
        private readonly HybridCache _hybridCache;
        public GetOpenOffersQueryHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            ICaptainRepository captainRepository, IOrderCaptainOfferRepository orderCaptainOfferRepository,
            IGoogleRoutesService googleRoutesService, HybridCache hybridCache)
        {
            _orderCaptainOfferRepository = orderCaptainOfferRepository;
            _googleRoutesService = googleRoutesService;
            _captainRepository = captainRepository;
            _hybridCache = hybridCache;
            _currentUser = currentUser;
            _userManager = userManager;
        }
        public async Task<OneOf<List<OpenOfferDto>, Error>> Handle(GetOpenOffersQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            var captain = await _captainRepository.GetCaptainByUserIdAsync(userId, cancellationToken);
            if (captain is null)
                return CaptainErrors.CaptainNotFound;

            if (!captain.IsVerified)
                return CaptainErrors.CaptainNotVerified;

            if (captain.AvailabilityStatus is not AvailabilityStatus.ONLINE)
                return CaptainErrors.CaptainNotOnline;

            if (captain.Vehicle is null)
                return CpatainVehicleErrors.VehicleNotFound;

            if (captain.Vehicle.VerificationStatus is not VerificationStatus.VERIFIED)
                return CpatainVehicleErrors.CaptainVehicleNotVerified;

            var captainLocationKey = $"{CacheKeysConstants.CaptainLocationKey}:{captain.Id}";
            var captainLocation = await _hybridCache.GetOrCreateAsync
            (
                captainLocationKey,
                async _ => await Task.FromResult<CaptainLocationDto?>(null),
                cancellationToken: cancellationToken
            );

            if (captainLocation is null)
                return CaptainErrors.CaptainLocationNotFound;

            var offers = await _orderCaptainOfferRepository.GetOpenOffersByCaptainIdAsync(captain.Id, cancellationToken);
            if (offers.Count == 0)
                return offers;

            var routeMatrix = await _googleRoutesService.ComputeRouteMatrixAsync
            (
                new RouteMatrixRequest
                {
                    Origin = new RouteLocation(captainLocation.Latitude, captainLocation.Longitude),
                    Destinations = offers.Select(o => new RouteLocation(o.Pickup.Location.Latitude, o.Pickup.Location.Longitude)).ToList(),
                    TravelMode = "DRIVE",
                    RoutingPreference = "TRAFFIC_AWARE"
                },
                cancellationToken
            );

            for (var i = 0; i < offers.Count; i++)
            {
                var offer = offers[i];

                var route = routeMatrix.FirstOrDefault(r => r.DestinationIndex == i);

                if (route?.DistanceMeters is int distanceMeters)
                    offer.PickupDistanceMeters = distanceMeters;

                if (route?.Duration is string duration && GoogleDurationHelper.TryParse(duration, out var durationSeconds))
                    offer.PickupEtaSeconds = durationSeconds;
            }
            return offers;
        }
    }
}