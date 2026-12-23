namespace Application.Features.Captains.Dtos
{
    public sealed class VehicleVerificationDto
    {
        public VerificationStatus Status { get; set; }
        public string? RejectionReason { get; set; }
        public List<VehiclePhotoVerificationDto> Photos { get; set; } = [];
    }
}