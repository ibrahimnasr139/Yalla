using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class Captain : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public bool HasOnboarded { get; set; }
        public decimal Rating { get; set; }
        public int RatingCount { get; set; }
        public int TripsCount { get; set; }
        public bool IsVerified { get; set; }
        public string? RejectionReason { get; set; }
        public string? SuspensionReason { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public AvailabilityStatus AvailabilityStatus { get; set; }
        public FinancialRestrictionReason? FinancialRestrictionReason { get; set; } = null;
        public DateTime? FinancialRestrictedAt { get; set; }
        public DateTime? AvailabilityChangedAt { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public DateTime? SuspendedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;
        public CaptainVehicle Vehicle { get; set; } = default!;
        public ICollection<CaptainDocument> Documents { get; set; } = [];
        public ICollection<OrderFinancial> OrderFinancials { get; set; } = [];
        public ICollection<OrderCaptainOffer> OrderCaptainOffers { get; set; } = [];
        public ICollection<OrderAssignment> OrderAssignments { get; set; } = [];
        public ICollection<OrderRating> OrderRatings { get; set; } = [];
    }
}