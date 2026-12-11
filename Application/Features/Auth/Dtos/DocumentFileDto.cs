namespace Application.Features.Auth.Dtos
{
    public sealed class DocumentFileDto
    {
        public VehiclePhotoType Side { get; set; }
        public Guid FileUploadId { get; set; }
    }
}