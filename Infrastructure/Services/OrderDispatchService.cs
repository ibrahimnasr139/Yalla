using Application.Contracts.Abstractions;
using Application.Contracts.BackgroundJobs;
using Application.Contracts.ExternalServices.Google.Routes;
using Application.Contracts.ExternalServices.Google.Routes.Dtos.ComputeRouteMatrix;
using Application.Contracts.Geographic;
using Application.Contracts.Notifications;
using Application.Features.Captains.Dtos;
using Application.Helpers;
using Domain.Enums;
using System.Globalization;

namespace Infrastructure.Services
{
    internal sealed class OrderDispatchService : IOrderDispatchService
    {
        private const double SearchRadiusMeters = 10_000;
        private const int H3Resolution = 9;
        private const int MaxCaptainsPerDispatch = 3;
        private static readonly TimeSpan OfferExpirationDelay = TimeSpan.FromSeconds(20);
        private readonly IOrderCaptainOfferRepository _orderCaptainOfferRepository;
        private readonly ICaptainLocationIndexService _locationIndexService;
        private readonly IOrderHubNotificationService _notificationService;
        private readonly IDispatchRetryScheduler _dispatchRetryScheduler;
        private readonly IOfferExpirationScheduler _expirationScheduler;
        private readonly IGoogleRoutesService _googleRoutesService;
        private readonly ICaptainRepository _captainRepository;
        private readonly IH3SearchService _h3SearchService;
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        public OrderDispatchService(IOrderRepository orderRepository, IOrderCaptainOfferRepository orderCaptainOfferRepository,
            ICaptainRepository captainRepository, ICaptainLocationIndexService locationIndexService,
            IH3SearchService h3SearchService, IGoogleRoutesService googleRoutesService,
            IOfferExpirationScheduler expirationScheduler, IDispatchRetryScheduler dispatchRetryScheduler,
            IOrderHubNotificationService notificationService, IUnitOfWork unitOfWork)
        {
            _orderCaptainOfferRepository = orderCaptainOfferRepository;
            _locationIndexService = locationIndexService;
            _googleRoutesService = googleRoutesService;
            _dispatchRetryScheduler = dispatchRetryScheduler;
            _expirationScheduler = expirationScheduler;
            _notificationService = notificationService;
            _captainRepository = captainRepository;
            _orderRepository = orderRepository;
            _h3SearchService = h3SearchService;
            _unitOfWork = unitOfWork;
        }
        public Task DispatchAsync(Guid orderId, Guid dispatchAttemptId, int farePiastres, CancellationToken cancellationToken)
        {
            return DispatchAsync(orderId, dispatchAttemptId, farePiastres, null, null, cancellationToken);
        }
        public async Task DispatchAsync(Guid orderId, Guid dispatchAttemptId, int farePiastres, string? optionId, Gender? passengerGender, CancellationToken cancellationToken)
        {
            VehicleType? vehicleType = null;
            VehicleCategory? vehicleCategory = null;
            if (optionId is not null)
            {
                if (!RideOptionHelper.TryGetVehicleSelection(optionId, out var selectedVehicleType, out vehicleCategory))
                    throw new ArgumentException($"Unsupported ride option '{optionId}'.", nameof(optionId));

                vehicleType = selectedVehicleType;
            }

            var order = await _orderRepository.GetOrderForDispatchRetryAsync(orderId, cancellationToken);
            if (order is null || order.Status != OrderStatus.SEARCHING)
                return;

            var previouslyOfferedCaptainIds = await _orderCaptainOfferRepository.GetPreviouslyOfferedCaptainIdsAsync(orderId, cancellationToken);
            var previousCaptainIds = previouslyOfferedCaptainIds.ToHashSet();

            var cells = _h3SearchService.GetCellsCoveringRadius(order.PickupLatitude, order.PickupLongitude, SearchRadiusMeters, H3Resolution);
            var captainIds = await _locationIndexService.GetCaptainIdsByCellsAsync(cells, cancellationToken);
            if (captainIds.Count == 0)
            {
                _dispatchRetryScheduler.Schedule(dispatchAttemptId, farePiastres, optionId, passengerGender);
                return;
            }

            var eligibleCaptainIds = optionId is null
                ? await _captainRepository.GetEligibleCaptainIdsAsync(captainIds.ToArray(), cancellationToken)
                : await _captainRepository.GetEligibleRideCaptainIdsAsync(captainIds.ToArray(), vehicleType!.Value,
                    vehicleCategory, passengerGender, cancellationToken);
            var newCaptainIds = eligibleCaptainIds.Where(id => !previousCaptainIds.Contains(id)).ToArray();
            if (newCaptainIds.Length == 0)
            {
                _dispatchRetryScheduler.Schedule(dispatchAttemptId, farePiastres, optionId, passengerGender);
                return;
            }

            var locations = await _locationIndexService.GetCaptainLocationsAsync(newCaptainIds, cancellationToken);
            var captainLocations = locations
                .Where(x => CalculateDistanceMeters(
                    order.PickupLatitude, order.PickupLongitude, x.Latitude, x.Longitude) <= SearchRadiusMeters)
                .ToList();

            if (captainLocations.Count == 0)
            {
                _dispatchRetryScheduler.Schedule(dispatchAttemptId, farePiastres, optionId, passengerGender);
                return;
            }

            var rankedCaptains = await GetRankedCaptainsAsync(captainLocations, order.PickupLatitude, order.PickupLongitude, cancellationToken);
            var selectedCaptains = rankedCaptains
                .Take(MaxCaptainsPerDispatch)
                .ToList();

            if (selectedCaptains.Count == 0)
            {
                _dispatchRetryScheduler.Schedule(dispatchAttemptId, farePiastres, optionId, passengerGender);
                return;
            }

            var offers = selectedCaptains.Select(captain =>
                new OrderCaptainOffer
                {
                    OrderId = orderId,
                    OrderDispatchAttemptId = dispatchAttemptId,
                    CaptainId = captain.CaptainId,
                    PassengerOfferedFarePiastres = farePiastres,
                }).ToList();

            await _orderCaptainOfferRepository.CreateOrderCaptainOffersAsync(offers, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);

            foreach (var offer in offers)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var openOffers = await _orderCaptainOfferRepository.GetOpenOffersByCaptainIdAsync(offer.CaptainId, cancellationToken);
                var openOffer = openOffers.FirstOrDefault(x => x.OfferId == offer.Id);
                if (openOffer is null)
                    continue;

                await _notificationService.SendNewOrderRequestAsync(offer.CaptainId, openOffer, cancellationToken);
                _expirationScheduler.Schedule(offer.Id, OfferExpirationDelay, optionId, passengerGender);
            }
        }
        private async Task<List<RankedCaptain>> GetRankedCaptainsAsync(IReadOnlyCollection<CaptainLocationDto> captainLocations, double pickupLatitude, double pickupLongitude, CancellationToken cancellationToken)
        {
            var rankedCaptains = new List<RankedCaptain>();
            foreach (var batch in captainLocations.Chunk(625))
            {
                var request = new RouteMatrixMultipleOriginsRequest
                {
                    Origins = batch.Select(x => new RouteLocation(x.Latitude, x.Longitude)).ToList(),
                    Destinations =
                    [
                        new RouteLocation(pickupLatitude, pickupLongitude)
                    ],
                    TravelMode = "DRIVE",
                    RoutingPreference = "TRAFFIC_AWARE"
                };

                var results = await _googleRoutesService.ComputeRouteMatrixAsync(request, cancellationToken);

                foreach (var result in results)
                {
                    if (result.DestinationIndex != 0 || result.Status?.Code != 0 || result.DistanceMeters is null || result.Duration is null)
                        continue;

                    if (result.OriginIndex < 0 || result.OriginIndex >= batch.Length)
                        continue;

                    if (!TryParseDurationSeconds(result.Duration, out var durationSeconds))
                        continue;

                    var captain = batch[result.OriginIndex];

                    rankedCaptains.Add(new RankedCaptain
                    {
                        CaptainId = captain.CaptainId,
                        DistanceMeters = result.DistanceMeters.Value,
                        DurationSeconds = durationSeconds
                    });
                }
            }

            return rankedCaptains
                .OrderBy(x => x.DurationSeconds)
                .ThenBy(x => x.DistanceMeters)
                .ToList();
        }
        private static bool TryParseDurationSeconds(string duration, out double seconds)
        {
            seconds = 0;
            if (!duration.EndsWith('s'))
                return false;

            return double.TryParse(duration[..^1], NumberStyles.Float, CultureInfo.InvariantCulture, out seconds);
        }
        private static double CalculateDistanceMeters(double lat1, double lon1, double lat2, double lon2)
        {
            const double earthRadiusMeters = 6_371_000;

            var lat1Radians = DegreesToRadians(lat1);
            var lat2Radians = DegreesToRadians(lat2);

            var deltaLatitude = DegreesToRadians(lat2 - lat1);
            var deltaLongitude = DegreesToRadians(lon2 - lon1);

            var a =
                Math.Pow(Math.Sin(deltaLatitude / 2), 2) +
                Math.Cos(lat1Radians) *
                Math.Cos(lat2Radians) *
                Math.Pow(Math.Sin(deltaLongitude / 2), 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return earthRadiusMeters * c;
        }
        private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180;
        private sealed class RankedCaptain
        {
            public Guid CaptainId { get; init; }
            public int DistanceMeters { get; init; }
            public double DurationSeconds { get; init; }
        }
    }
}