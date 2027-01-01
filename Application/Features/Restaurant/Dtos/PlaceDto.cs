namespace Application.Features.Restaurant.Dtos
{
    public sealed class PlaceDto
    {
        public string Id { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Category { get; set; } = default!;
        public string? Cuisine { get; set; }
        public double? Rating { get; set; }
        public int? RatingCount { get; set; }
        public string? ImageUrl { get; set; }
        public bool? IsOpen { get; set; }
        public string? Badge { get; set; }
        public double? DistanceMeters { get; set; }
    }
}