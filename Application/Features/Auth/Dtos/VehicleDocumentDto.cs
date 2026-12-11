namespace Application.Features.Auth.Dtos
{
    public sealed class VehicleDocumentDto
    {
        public CaptainDocumentType DocumentType { get; set; }
        public string DocumentNumber { get; set; } = default!;
        public DateOnly IssuedAt { get; set; }
        public DateOnly ExpiresAt { get; set; }
        public List<DocumentFileDto> Files { get; set; } = [];
    }
}