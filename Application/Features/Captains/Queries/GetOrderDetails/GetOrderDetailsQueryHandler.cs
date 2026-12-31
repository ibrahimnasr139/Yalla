using Application.Contracts.Repositories;
using Application.Features.Captains.Dtos;
using Application.Features.Orders.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Captains.Queries.GetOrderDetails
{
    internal sealed class GetOrderDetailsQueryHandler : IRequestHandler<GetOrderDetailsQuery, OneOf<CaptainOrderDetailsDto, Error>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICaptainRepository _captainRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUser _currentUser;
        public GetOrderDetailsQueryHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
             ICaptainRepository captainRepository, IOrderRepository orderRepository)
        {
            _captainRepository = captainRepository;
            _orderRepository = orderRepository;
            _currentUser = currentUser;
            _userManager = userManager;
        }
        public async Task<OneOf<CaptainOrderDetailsDto, Error>> Handle(GetOrderDetailsQuery request, CancellationToken cancellationToken)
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

            var order = await _orderRepository.GetOrderDetailsForCaptainAsync(request.OrderId, captain.Id, cancellationToken);
            if (order is null)
                return OrderErrors.OrderNotFound;

            var assignment = order.OrderAssignments.FirstOrDefault(item => item.CaptainId == captain.Id);
            var passenger = new PassengerDto
            {
                Name = $"{order.Passenger.User.FirstName} {order.Passenger.User.LastName}".Trim(),
                Phone = order.Passenger.User.PhoneNumber ?? string.Empty
            };

            var agreedFarePiastres = order.OrderFinancial?.GrossFarePiastres
                ?? order.RideOrder?.AgreedFarePiastres
                ?? assignment?.AcceptedOffer?.PassengerOfferedFarePiastres;

            var commissionRateBasisPoints = order.OrderFinancial?.CommissionRateBasisPoints ?? 1_500;
            var commissionPiastres = order.OrderFinancial?.CommissionAmountPiastres
                ?? (agreedFarePiastres is int fareForCommission
                    ? (int)Math.Round(fareForCommission * commissionRateBasisPoints / 10_000m, MidpointRounding.AwayFromZero)
                    : null);
            var captainNetPiastres = order.OrderFinancial?.CaptainNetAmountPiastres
                ?? (agreedFarePiastres is int fareForNet && commissionPiastres is int commission
                    ? fareForNet - commission
                    : null);
            var collectedPayments = order.Payments.Where(payment => payment.Status is PaymentStatus.COLLECTED).ToList();
            var cashPayments = order.Payments
                .Where(payment => payment.Method is PaymentMethod.CASH && payment.AmountPiastres > 0)
                .ToList();
            CollectAt? collectAt = order.ServiceType switch
            {
                ServiceType.PARCEL => order.ParcelOrder?.PaidBy switch
                {
                    PaidBy.SENDER => CollectAt.PICKUP,
                    PaidBy.RECEIVER => CollectAt.DELIVERY,
                    _ => null
                },
                ServiceType.RIDE or ServiceType.STORE_DELIVERY => CollectAt.DELIVERY,
                _ => null
            };
            var receipt = order.StoreDeliveryOrder?.DeliveryReceipts
                .OrderByDescending(item => item.PurchasedAt)
                .FirstOrDefault();
            var isCompleted = order.Status is OrderStatus.COMPLETED;

            return new CaptainOrderDetailsDto
            {
                OrderId = order.Id,
                OrderNumber = order.OrderNumber,
                ServiceType = order.ServiceType,
                Status = order.Status,
                Pickup = new PickupDto
                {
                    Label = order.PickupLabel,
                    Location = new Application.Contracts.ExternalServices.Google.Places.Dtos.Common.GooglePlaceLocationDto
                    {
                        Latitude = order.PickupLatitude,
                        Longitude = order.PickupLongitude
                    }
                },
                Destination = new PickupDto
                {
                    Label = order.DestinationLabel,
                    Location = new Application.Contracts.ExternalServices.Google.Places.Dtos.Common.GooglePlaceLocationDto
                    {
                        Latitude = order.DestinationLatitude,
                        Longitude = order.DestinationLongitude
                    }
                },
                Pricing = new OrderPricingDto
                {
                    AgreedFarePiastres = agreedFarePiastres,
                    CommissionRateBasisPoints = commissionRateBasisPoints,
                    CaptainNetPiastres = captainNetPiastres,
                    CashToCollectPiastres = cashPayments.Count == 0 ? null : cashPayments.Sum(payment => payment.AmountPiastres),
                    CollectAt = collectAt,
                    CommissionPiastres = commissionPiastres,
                    CollectedPiastres = collectedPayments.Count == 0 ? null : collectedPayments.Sum(payment => payment.AmountPiastres),
                    TipPiastres = order.OrderRating?.TipPiastres is > 0 ? order.OrderRating.TipPiastres : null
                },
                AcceptedAt = assignment?.AssignedAt,
                CancelledBy = order.CancelledByType switch
                {
                    CancelledByType.PASSENGER => "CUSTOMER",
                    CancelledByType.CAPTAIN => "CAPTAIN",
                    CancelledByType.SYSTEM => "SYSTEM",
                    _ => null
                },
                Details = order.ServiceType switch
                {
                    ServiceType.RIDE => new OrderDetailsDto
                    {
                        VehicleType = order.RideOrder?.VehicleType,
                        PassengerNote = order.RideOrder?.PassengerNote
                    },
                    ServiceType.PARCEL when order.ParcelOrder is not null => new OrderDetailsDto
                    {
                        PackageType = order.ParcelOrder.PackageType,
                        PackageSize = order.ParcelOrder.PackageSize,
                        Description = order.ParcelOrder.PackageDescription,
                        Quantity = order.ParcelOrder.Quantity,
                        IsFragile = order.ParcelOrder.IsFragile,
                        DeclaredValuePiastres = order.ParcelOrder.DeclaredValuePiastres,
                        PaidBy = order.ParcelOrder.PaidBy,
                        DeliveryNotes = order.ParcelOrder.DeliveryNotes,
                        Sender = new PassengerDto { Name = order.ParcelOrder.SenderName, Phone = order.ParcelOrder.SenderPhone },
                        Receiver = new PassengerDto { Name = order.ParcelOrder.ReceiverName, Phone = order.ParcelOrder.ReceiverPhone }
                    },
                    ServiceType.STORE_DELIVERY when order.StoreDeliveryOrder is not null => new OrderDetailsDto
                    {
                        StoreName = order.StoreDeliveryOrder.StoreNameSnapshot,
                        Items = order.StoreDeliveryOrder.DeliveryItems.Select(item => new OfferDeliveryItemDto
                        {
                            Name = item.Name,
                            Quantity = item.Quantity,
                            Unit = item.Unit,
                            Details = item.Details
                        }).ToList(),
                        Source = order.StoreDeliveryOrder.Source.ToString(),
                        EstimatedItemsAmountPiastres = order.StoreDeliveryOrder.ItemsSubtotalPiastres,
                        CustomerInstructions = order.StoreDeliveryOrder.CustomerInstructions,
                        Customer = passenger,
                        Receipt = receipt is null ? null : new DeliveryReceiptSummaryDto
                        {
                            AmountPiastres = receipt.AmountPiastres,
                            PurchasedAt = receipt.PurchasedAt
                        }
                    },
                    _ => throw new InvalidOperationException($"Order {order.Id} has inconsistent details for service type {order.ServiceType}.")
                },
                Passenger = passenger,
                Timeline = order.Status is OrderStatus.COMPLETED or OrderStatus.CANCELLED
                    ? new OrderTimelineDto
                    {
                        CreatedAt = order.CreatedAt,
                        AcceptedAt = assignment?.AssignedAt,
                        ArrivedAt = assignment?.CaptainArrivedAt,
                        StartedAt = assignment?.StartedAt,
                        CompletedAt = order.CompletedAt,
                        CancelledAt = order.CancelledAt
                    }
                    : null,
                CancelReason = order.CancelReasonCode?.ToString(),
                RatingStars = order.OrderRating?.Stars > 0 ? order.OrderRating.Stars : null,
                DistanceMeters = isCompleted ? order.EstimatedDistanceMeters : null,
                DurationSeconds = isCompleted && assignment?.StartedAt is DateTime startedAt && order.CompletedAt is DateTime completedAt
                    ? (int)(completedAt - startedAt).TotalSeconds
                    : null
            };
        }
    }
}