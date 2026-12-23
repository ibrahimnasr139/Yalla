namespace Application.Features.Captains.Dtos
{
    public sealed class RequiredDocumentDto
    {
        public CaptainDocumentType Type { get; set; }
        public Guid? VehicleId { get; set; }
        public VerificationStatus Status { get; set; }
        public bool IsRequired { get; set; }
        public bool RequiresExpiryDate { get; set; }
        public bool RequiresBackSide { get; set; }
        public DateOnly? ExpiresAt { get; set; }
        public int? DaysUntilExpiry { get; set; }
        public DocumentExpiryState ExpiryState { get; set; }
        public string? RejectionReason { get; set; }
        public bool CanReplace { get; set; }
        public DocumentReplacementDto? Replacement { get; set; }
    }
}