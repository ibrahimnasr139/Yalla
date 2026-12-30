using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class CaptainVehicle : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public VehicleType Type { get; set; }
        public string Make { get; set; } = default!;
        public string Model { get; set; } = default!;
        public int Year { get; set; }
        public string Color { get; set; } = default!;
        public string? PlateNumber { get; set; }
        public bool IsActive { get; set; }
        public string? RejectionReason { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public VehicleCategory VehicleCategory { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid CaptainId { get; set; } = default!;
        public Captain Captain { get; set; } = default!;
        public ICollection<CaptainVehiclePhoto> Photos { get; set; } = [];
        public ICollection<CaptainDocument> Documents { get; set; } = [];
    }
}