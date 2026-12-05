namespace Application.Features.Orders.Dtos
{
    public sealed class DeliveryItemDto
    {
        public string Name { get; set; } = null!;
        public string? Details { get; set; }
        public decimal Quantity { get; set; }
        public string? Unit { get; set; }
    }
}