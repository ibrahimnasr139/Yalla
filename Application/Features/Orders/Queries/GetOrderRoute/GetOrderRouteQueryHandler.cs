using Application.Contracts.ExternalServices.Google.Routes;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRoute;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;
using Application.Contracts.Repositories;
using Application.Features.Orders.Dtos;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Orders.Queries.GetOrderRoute
{
    internal sealed class GetOrderRouteQueryHandler : IRequestHandler<GetOrderRouteQuery, OneOf<OrderRouteDto, Error>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGoogleRoutesService _googleRoutesService;
        private readonly ICaptainRepository _captainRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUser _currentUser;
        public GetOrderRouteQueryHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
             ICaptainRepository captainRepository, IOrderRepository orderRepository, IGoogleRoutesService googleRoutesService)
        {
            _googleRoutesService = googleRoutesService;
            _orderRepository = orderRepository;
            _captainRepository = captainRepository;
            _currentUser = currentUser;
            _userManager = userManager;
        }
        public async Task<OneOf<OrderRouteDto, Error>> Handle(GetOrderRouteQuery request, CancellationToken cancellationToken)
        {
            if (!ValidLocationHelper.IsValidLocation(request.OriginLat, request.OriginLng))
                return OrderErrors.InvalidPickupLocation;

            if (!Enum.IsDefined(request.Target))
                return OrderErrors.InvalidRouteTarget;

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

            var order = await _orderRepository.GetOrderRouteForCaptainAsync(request.OrderId, captain.Id, cancellationToken);
            if (order is null)
                return OrderErrors.OrderNotFound;

            var destination = request.Target switch
            {
                Target.PICKUP => new RouteLocation(order.PickupLatitude, order.PickupLongitude),
                Target.DESTINATION => new RouteLocation(order.DestinationLatitude, order.DestinationLongitude),
                _ => throw new InvalidOperationException($"Unsupported route target {request.Target}.")
            };

            var routeResponse = await _googleRoutesService.ComputeRouteAsync
            (
                new ComputeRouteRequest
                {
                    Origin = new RouteLocation(request.OriginLat, request.OriginLng),
                    Destination = destination
                },
                cancellationToken
            );

            var route = routeResponse.Routes.FirstOrDefault();
            if (route is null)
                return OrderErrors.RouteNotFound;

            if (!GoogleDurationHelper.TryParse(route.Duration, out var durationSeconds))
                return OrderErrors.InvalidRouteDuration;

            return new OrderRouteDto
            {
                Polyline = route.Polyline.EncodedPolyline,
                DistanceMeters = route.DistanceMeters,
                DurationSeconds = durationSeconds
            };
        }
    }
}