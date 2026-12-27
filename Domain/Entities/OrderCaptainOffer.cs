using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class OrderCaptainOffer : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public int DispatchRound { get; set; } = 1;
        public int PassengerOfferedFarePiastres { get; set; }
        public int? CaptainCounterFarePiastres { get; set; }
        public string? CaptainMessage { get; set; }
        public CaptainOfferStatus Status { get; set; } = CaptainOfferStatus.WAITING;
        public CounterOfferStatus? CounterOfferStatus { get; set; }
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public DateTime? CaptainRespondedAt { get; set; }
        public DateTime? PassengerRespondedAt { get; set; }
        public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddSeconds(20);
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid CaptainId { get; set; }
        public Captain Captain { get; set; } = default!;
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default!;
        public OrderAssignment? OrderAssignment { get; set; }
    }
}