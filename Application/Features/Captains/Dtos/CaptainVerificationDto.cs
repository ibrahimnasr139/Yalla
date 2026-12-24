namespace Application.Features.Captains.Dtos
{
    public sealed class CaptainVerificationDto
    {
        public VerificationStatus Status { get; set; }
        public bool CanGoOnline { get; set; }
        public List<RequiredDocumentDto> RequiredDocuments { get; set; } = [];
        public VehicleVerificationDto? Vehicle { get; set; }
        public string? RejectionReason { get; set; }
        public string? SuspensionReason { get; set; }
        public FinancialRestrictionReason? FinancialRestriction { get; set; }
    }
}