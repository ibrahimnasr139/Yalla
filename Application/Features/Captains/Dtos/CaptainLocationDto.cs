namespace Application.Features.Captains.Dtos
{
    public sealed class CaptainLocationDto
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Heading { get; set; }
        public double? Speed { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}