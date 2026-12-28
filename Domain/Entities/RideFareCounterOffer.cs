using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class RideFareCounterOffer : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public int RoundNumber { get; set; } = 1;
        public int ProposedFarePiastres { get; set; }
        public string? Message { get; set; }
        public CounterOfferStatus Status { get; set; } = CounterOfferStatus.PENDING;
        public ProposedByType ProposedByType { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? RespondedAt { get; set; }
        public Guid OrderCaptainOfferId { get; set; }
        public OrderCaptainOffer OrderCaptainOffer { get; set; } = default!;
        public Guid? PreviousCounterOfferId { get; set; }
        public RideFareCounterOffer? PreviousCounterOffer { get; set; }
    }
}