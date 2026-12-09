using Application.Contracts.Abstractions;
using Application.Contracts.ExternalServices.Google.Routes;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRoute;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;
using Application.Contracts.Repositories;
using Application.Features.Restaurant.Dtos;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Restaurant.Queries.GetRestaurantCartQuote
{
    internal sealed class GetRestaurantCartQuoteQueryHandler : IRequestHandler<GetRestaurantCartQuoteQuery, OneOf<RestaurantCartQuoteDto, Error>>
    {
        private readonly IDeliveryFeeCalculator _deliveryFeeCalculator;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGoogleRoutesService _googleRoutesService;
        private readonly IPassengerRepository _passengerRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly ICartRepository _cartRepository;
        private readonly IETACalculator _etaCalculator;
        private readonly ICurrentUser _currentUser;

        public GetRestaurantCartQuoteQueryHandler(UserManager<ApplicationUser> userManager, ICurrentUser currentUser,
            IGoogleRoutesService googleRoutesService, IDeliveryFeeCalculator deliveryFeeCalculator,
            IETACalculator etaCalculator, IStoreRepository storeRepository, IPassengerRepository passengerRepository,
            ICartRepository cartRepository)
        {
            _deliveryFeeCalculator = deliveryFeeCalculator;
            _googleRoutesService = googleRoutesService;
            _passengerRepository = passengerRepository;
            _storeRepository = storeRepository;
            _cartRepository = cartRepository;
            _etaCalculator = etaCalculator;
            _userManager = userManager;
            _currentUser = currentUser;
        }
        public async Task<OneOf<RestaurantCartQuoteDto, Error>> Handle(GetRestaurantCartQuoteQuery request, CancellationToken cancellationToken)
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

            var store = await _storeRepository.GetStoreByIdAsync(request.RestaurantId, cancellationToken);
            if (store is null)
                return StoreErrors.StoreNotFound;

            if (!ValidLocationHelper.IsValidLocation(store.Latitude, store.Longitude))
                return StoreErrors.InvalidLocation;

            if (!ValidLocationHelper.IsValidLocation(request.DestLat, request.DestLng))
                return StoreErrors.InvalidLocation;

            var cartDto = await _cartRepository.GetRestaurantCartAsync(passenger.Id, request.RestaurantId, cancellationToken);
            if (cartDto?.Cart is null || !cartDto.Cart.Items.Any())
                return CartErrors.CartNotFoundOrEmpty;

            var routeRequest = new ComputeRouteRequest
            {
                Origin = new RouteLocation(store.Latitude, store.Longitude),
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

            var cart = cartDto.Cart;
            return new RestaurantCartQuoteDto
            {
                ItemsSubtotalPiastres = cart.ItemsSubtotalPiastres,
                DiscountTotalPiastres = cart.DiscountTotalPiastres,
                ItemsTotalPiastres = cart.ItemsTotalPiastres,
                DeliveryFeePiastres = shippingFee,
                TotalPiastres = cart.ItemsTotalPiastres + shippingFee,
                EtaMin = etaMin,
                EtaMax = etaMax,
                DistanceMeters = route.DistanceMeters,
                FreeDelivery = shippingFee == 0,
                CanCheckout = cart.CanCheckout,
            };
        }
    }
}