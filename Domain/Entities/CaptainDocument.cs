using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class CaptainDocument : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public DocumentType DocumentType { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public string? RejectionReason { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid CaptainId { get; set; } = default!;
        public Captain Captain { get; set; } = default!;
        public Guid FileUploadId { get; set; } = default!;
        public FileUpload FileUpload { get; set; } = default!;
    }
}