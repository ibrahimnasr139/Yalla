using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class Captain : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public decimal Rating { get; set; }
        public int RatingCount { get; set; }
        public int TripsCount { get; set; }
        public AccountStatus AccountStatus { get; set; }
        public bool IsVerified { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;
        public CaptainLocation? Location { get; set; }
        public ICollection<CaptainVehicle> Vehicles { get; set; } = [];
        public ICollection<CaptainDocument> Documents { get; set; } = [];
    }
}