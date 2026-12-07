namespace Application.Features.Restaurant.Dtos
{
    public sealed record CartItemDto
    {
        public Guid Id { get; set; }
        public Guid MenuItemId { get; set; }
        public string Name { get; set; } = default!;
        public string? ImageUrl { get; set; }
        public List<CartOptionDto>? Options { get; set; }
        public int Quantity { get; set; }
        public string? Notes { get; set; }
        public int UnitPricePiastres { get; set; }
        public int LineSubtotalPiastres { get; set; }
        public int LineDiscountPiastres { get; set; }
        public int LineTotalPiastres { get; set; }
        public string? Issue { get; set; }
    }
}