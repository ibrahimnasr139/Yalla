using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class CaptainDocumentFile : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public VehiclePhotoType Side { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Guid CaptainDocumentId { get; set; }
        public CaptainDocument CaptainDocument { get; set; } = default!;
        public Guid FileUploadId { get; set; }
        public FileUpload FileUpload { get; set; } = default!;
    }
}
