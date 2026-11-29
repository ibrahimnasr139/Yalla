namespace Application.Features.Supermarkets.Dtos
{
    public sealed class NearbySupermarketDto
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
        public int? DistanceMeters { get; set; }
        public int? EtaMin { get; set; }
        public int? EtaMax { get; set; }
        public decimal DeliveryFee { get; set; }
        public bool FreeDelivery { get; set; }
    }
}