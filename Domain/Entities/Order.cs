using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class Order : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string OrderNumber { get; set; } = null!;
        public string IdempotencyKey { get; set; } = null!;
        public string PickupLabel { get; set; } = string.Empty;
        public double PickupLatitude { get; set; }
        public double PickupLongitude { get; set; }
        public string DestinationLabel { get; set; } = string.Empty;
        public double DestinationLatitude { get; set; }
        public double DestinationLongitude { get; set; }
        public int EstimatedDistanceMeters { get; set; }
        public int EstimatedDurationSeconds { get; set; }
        public ServiceType ServiceType { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.SEARCHING;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public CancelledByType? CancelledByType { get; set; }
        public CancelReasonCode? CancelReasonCode { get; set; }
        public string? CancelReason { get; set; }
        public string? CancelledById { get; set; }
        public ApplicationUser? CancelledBy { get; set; }
        public Guid PassengerId { get; set; }
        public Passenger Passenger { get; set; } = default!;
        public ParcelOrder? ParcelOrder { get; set; }
        public StoreDeliveryOrder? StoreDeliveryOrder { get; set; }
        public RideOrder? RideOrder { get; set; }
        public ICollection<OrderPayment> Payments { get; set; } = [];
        public ICollection<OrderAttachment> OrderAttachments { get; set; } = [];
        public ICollection<Notification> Notifications { get; set; } = [];
        public OrderFinancial OrderFinancial { get; set; } = default!;
        public ICollection<OrderCaptainOffer> OrderCaptainOffers { get; set; } = [];
        public ICollection<OrderAssignment> OrderAssignments { get; set; } = [];
        public ICollection<OrderDispatchAttempt> OrderDispatchAttempts { get; set; } = [];
        public OrderRating OrderRating { get; set; } = default!;
    }
}