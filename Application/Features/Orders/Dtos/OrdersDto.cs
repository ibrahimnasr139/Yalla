namespace Application.Features.Orders.Dtos
{
    public sealed class OrdersDto
    {
        public List<OrderItemDto> Items { get; set; } = [];
    }
}