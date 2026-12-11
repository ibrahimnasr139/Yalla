using Domain.Abstractions;

namespace Domain.Entities
{
    public sealed class CaptainLocation : IAuditable
    {
        public Guid CaptainId { get; set; } = default!;
        public Captain Captain { get; set; } = default!;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string H3Index { get; set; } = default!;
        public double? Heading { get; set; }
        public double? Accuracy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}