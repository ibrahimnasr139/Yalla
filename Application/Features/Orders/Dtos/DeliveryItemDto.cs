namespace Application.Features.Orders.Dtos
{
    public sealed class DeliveryItemDto
    {
        public string Name { get; set; } = default!;
        public decimal Quantity { get; set; }
        public string? Unit { get; set; }
    }
}