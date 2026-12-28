using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class OrderCaptainOffer : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public int PassengerOfferedFarePiastres { get; set; }
        public CaptainOfferStatus Status { get; set; } = CaptainOfferStatus.WAITING;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public DateTime? CaptainRespondedAt { get; set; }
        public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddSeconds(20);
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid CaptainId { get; set; }
        public Captain Captain { get; set; } = default!;
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default!;
        public Guid OrderDispatchAttemptId { get; set; }
        public OrderDispatchAttempt OrderDispatchAttempt { get; set; } = default!;
        public OrderAssignment? OrderAssignment { get; set; }
        public ICollection<RideFareCounterOffer> RideFareCounterOffers { get; set; } = [];
    }
}