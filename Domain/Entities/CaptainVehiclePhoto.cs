using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class CaptainVehiclePhoto : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string? RejectionReason { get; set; }
        public VehiclePhotoType PhotoType { get; set; }
        public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.PENDING;
        public DateTime? ReviewedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? SupersededAt { get; set; }
        public Guid VehicleId { get; set; } = default!;
        public CaptainVehicle CaptainVehicle { get; set; } = default!;
        public Guid FileUploadId { get; set; } = default!;
        public FileUpload FileUpload { get; set; } = default!;
        public Guid? ReplacesPhotoId { get; set; }
        public CaptainVehiclePhoto? ReplacesPhoto { get; set; }
    }
}