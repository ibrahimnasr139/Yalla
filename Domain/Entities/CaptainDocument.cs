using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class CaptainDocument : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string? RejectionReason { get; set; }
        public string? DocumentNumberEncrypted { get; set; }
        public string? DocumentNumberLast4 { get; set; }
        public int LastExpiryReminderStage { get; set; }
        public CaptainDocumentType DocumentType { get; set; }
        public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.PENDING;
        public DateOnly? IssuedAt { get; set; }
        public DateOnly? ExpiresAt { get; set; }
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ReviewedAt { get; set; }
        public DateTime? SuspendedAt { get; set; }
        public DateTime? SupersededAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid CaptainId { get; set; } = default!;
        public Captain Captain { get; set; } = default!;
        public Guid VehicleId { get; set; } = default!;
        public CaptainVehicle CaptainVehicle { get; set; } = default!;
        public Guid? ReplacesDocumentId { get; set; }
        public CaptainDocument? ReplacesDocument { get; set; }
        public ICollection<CaptainDocumentFile> Files { get; set; } = [];
        public ICollection<Notification> Notifications { get; set; } = [];
    }
}