namespace Application.Features.Stores.Dtos
{
    public sealed class StoreDto
    {
        public string Id { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Category { get; set; } = null!;
        public string Cuisine { get; set; } = null!;
        public double Rating { get; set; }
        public int RatingCount { get; set; }
        public string ImageUrl { get; set; } = null!;
        public bool IsOpen { get; set; }
        public string StatusText { get; set; } = null!;
        public string? Badge { get; set; }
        public string Address { get; set; } = null!;
        public StoreLocation Location { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public int DeliveryFeePiastres { get; set; }
        public int DistanceMeters { get; set; }
        public bool HasMenu { get; set; }
    }
}