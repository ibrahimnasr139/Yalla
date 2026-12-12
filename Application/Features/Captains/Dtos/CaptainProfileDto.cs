using Application.Features.Auth.Dtos;

namespace Application.Features.Captains.Dtos
{
    public sealed class CaptainProfileDto
    {
        public Guid Id { get; set; }
        public UserDto User { get; set; } = default!;
        public string Nationality { get; set; } = "EG";
        public decimal Rating { get; set; }
        public int RatingCount { get; set; }
        public int TripsCount { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public AvailabilityStatus AvailabilityStatus { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}