namespace Application.Features.Auth.Dtos
{
    public sealed class VehiclePhotoDto
    {
        public VehiclePhotoType PhotoType { get; set; }
        public Guid FileUploadId { get; set; }
    }
}