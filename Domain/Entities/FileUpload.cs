using Domain.Abstractions;
using Domain.Enums;

namespace Domain.Entities
{
    public sealed class FileUpload : IAuditable
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public long Size { get; set; }
        public FileType Type { get; set; }
        public FileStatus Status { get; set; }
        public string Url { get; set; } = string.Empty;
        public string StorageProvider { get; set; } = "Bunny";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string UploadedBy { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = default!;
        public ICollection<OrderAttachment> OrderAttachments { get; set; } = [];
        public ICollection<CaptainVehiclePhoto> CaptainVehiclePhotos { get; set; } = [];
        public ICollection<CaptainDocumentFile> CaptainDocumentFiles { get; set; } = [];
        public ICollection<DeliveryReceipt> DeliveryReceipts { get; set; } = [];
    }
}