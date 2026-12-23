namespace Application.Features.Captains.Dtos
{
    public sealed class CaptainVehicleDetailsDto
    {
        public Guid Id { get; set; }
        public VehicleType Type { get; set; }
        public string Make { get; set; } = default!;
        public string Model { get; set; } = default!;
        public int Year { get; set; }
        public string Color { get; set; } = default!;
        public string PlateNumber { get; set; } = default!;
        public bool IsActive { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public string? RejectionReason { get; set; }
    }
}