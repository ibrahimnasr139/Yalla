namespace Application.Features.Captains.Dtos
{
    public sealed class VehiclePhotoVerificationDto
    {
        public VehiclePhotoType Type { get; set; }
        public VerificationStatus Status { get; set; }
        public string? RejectionReason { get; set; }
    }
}