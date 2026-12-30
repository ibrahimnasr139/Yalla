using Application.Contracts.Abstractions;
using Application.Contracts.ExternalServices.Google.Routes;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRoute;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;
using Application.Contracts.Repositories;
using Application.Features.Orders.Dtos;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Orders.Queries.GetRideQuote
{
    internal sealed class GetQuoteQueryHandler : IRequestHandler<GetQuoteQuery, OneOf<OrderQuoteDto, Error>>
    {
        private const int NegotiationRangePiastres = 1500;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGoogleRoutesService _googleRoutesService;
        private readonly IPassengerRepository _passengerRepository;
        private readonly ICaptainRepository _captainRepository;
        private readonly IFareCalculator _fareCalculator;
        private readonly ICurrentUser _currentUser;
        public GetQuoteQueryHandler(IPassengerRepository passengerRepository, IGoogleRoutesService googleRoutesService,
            ICurrentUser currentUser, UserManager<ApplicationUser> userManager, IFareCalculator fareCalculator,
            ICaptainRepository captainRepository)
        {
            _passengerRepository = passengerRepository;
            _googleRoutesService = googleRoutesService;
            _captainRepository = captainRepository;
            _fareCalculator = fareCalculator;
            _userManager = userManager;
            _currentUser = currentUser;
        }
        public async Task<OneOf<OrderQuoteDto, Error>> Handle(GetQuoteQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            var passenger = await _passengerRepository.GetPassengerByUserIdAsync(userId, cancellationToken);
            if (passenger is null)
                return PassengerErrors.PassengerNotFound;

            if (!(ValidLocationHelper.IsValidLocation(request.PickupLatitude, request.PickupLongitude)) ||
                !(ValidLocationHelper.IsValidLocation(request.DestinationLatitude, request.DestinationLongitude)))
                return StoreErrors.InvalidLocation;

            var captains = await _captainRepository.GetAllCaptainOnlineAsync(cancellationToken);
            if (user.Gender == Gender.FEMALE)
            {
                captains = captains.Where(c => c.Vehicle.Type == VehicleType.CAR ||
                 (c.Vehicle.Type is VehicleType.MOTORCYCLE or VehicleType.SCOOTER && c.User.Gender == Gender.FEMALE)).ToList();
            }

            var routeRequest = new ComputeRouteRequest
            {
                Origin = new RouteLocation(request.PickupLatitude, request.PickupLongitude),
                Destination = new RouteLocation(request.DestinationLatitude, request.DestinationLongitude)
            };
            var routeResponse = await _googleRoutesService.ComputeRouteAsync(routeRequest, cancellationToken);

            var route = routeResponse.Routes.FirstOrDefault();
            if (route is null)
                return OrderErrors.RouteNotFound;

            if (!GoogleDurationHelper.TryParse(route.Duration, out var durationSeconds))
                return OrderErrors.InvalidRouteDuration;

            var availableCategories = captains.Select(c => new { c.Vehicle.Type, c.Vehicle.VehicleCategory })
                .Distinct()
                .ToList();

            var options = availableCategories
                .Select(category =>
                {
                    var recommendedFare = _fareCalculator.CalculateRideFare(category.Type, category.VehicleCategory, route.DistanceMeters, durationSeconds);
                    var minimumFare = Math.Max(0, recommendedFare - NegotiationRangePiastres);
                    var maximumFare = recommendedFare + NegotiationRangePiastres;
                    return new QuoteOptionDto
                    {
                        Id = GetOptionId(category.Type, category.VehicleCategory),
                        VehicleType = category.Type,
                        VehicleCategory = category.VehicleCategory,
                        Name = GetOptionName(category.Type, category.VehicleCategory),
                        Description = GetOptionDescription(category.Type),
                        EtaSeconds = durationSeconds,
                        RecommendedFarePiastres = recommendedFare,
                        MinimumFarePiastres = minimumFare,
                        MaximumSuggestedFarePiastres = maximumFare
                    };
                })
                .ToList();

            return new OrderQuoteDto
            {
                ServiceType = request.ServiceType,
                VehicleType = request.VehicleType,
                EstimatedDistanceMeters = route.DistanceMeters,
                EstimatedDurationSeconds = durationSeconds,
                Route = new QuoteRouteDto
                {
                    EncodedPolyline = route.Polyline.EncodedPolyline,
                },
                Options = options
            };
        }
        private static string GetOptionId(VehicleType vehicleType, VehicleCategory? vehicleCategory)
        {
            return vehicleType switch
            {
                VehicleType.CAR when vehicleCategory == VehicleCategory.ECONOMY => "CAR_ECONOMY",
                VehicleType.CAR when vehicleCategory == VehicleCategory.COMFORT => "CAR_COMFORT",
                VehicleType.MOTORCYCLE => "MOTORCYCLE",
                VehicleType.SCOOTER => "SCOOTER",
                _ => throw new ArgumentException("Invalid vehicle category.")
            };
        }
        private static string GetOptionName(VehicleType vehicleType, VehicleCategory? vehicleCategory)
        {
            return vehicleType switch
            {
                VehicleType.CAR when vehicleCategory == VehicleCategory.ECONOMY => "اقتصادي",
                VehicleType.CAR when vehicleCategory == VehicleCategory.COMFORT => "مريح",
                VehicleType.MOTORCYCLE => "موتوسيكل",
                VehicleType.SCOOTER => "سكوتر",
                _ => "غير معروف"
            };
        }
        private static string GetOptionDescription(VehicleType vehicleType)
        {
            return vehicleType switch
            {
                VehicleType.CAR => "حتى ٤ ركاب",
                VehicleType.MOTORCYCLE => "لراكب واحد",
                VehicleType.SCOOTER => "لراكب واحد",
                _ => string.Empty
            };
        }
    }
}