using Application.Features.Captains.Dtos;

namespace Application.Features.Captains.Commands.UploadCaptainDocument
{
    public sealed record UploadCaptainDocumentCommand(CaptainDocumentType DocumentType, Guid? VehicleId, DateOnly? ExpiresAt,
        DateOnly? IssuedAt, string? DocumentNumber, ICollection<CaptainDocumentFileDto> Files) : IRequest<OneOf<string, Error>>;
}