namespace Application.Features.Captains.Dtos
{
    public sealed class CaptainLocationDto
    {
        public Guid CaptainId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Heading { get; set; }
        public double? Speed { get; set; }
        public string H3CellId { get; set; } = null!;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}