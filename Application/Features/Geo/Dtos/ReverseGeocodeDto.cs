namespace Application.Features.Geo.Dtos
{
    public sealed class ReverseGeocodeDto
    {
        public string Label { get; set; } = null!;
        public string Formatted { get; set; } = null!;
        public string? Street { get; set; }
        public string? City { get; set; }
    }
}