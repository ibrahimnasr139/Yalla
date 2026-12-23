namespace Application.Features.Captains.Dtos
{
    public sealed class DocumentReplacementDto
    {
        public VerificationStatus Status { get; set; }
        public DateTime SubmittedAt { get; set; }
        public string? RejectionReason { get; set; }
    }
}