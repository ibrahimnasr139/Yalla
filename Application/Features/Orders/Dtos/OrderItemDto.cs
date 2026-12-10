namespace Application.Features.Orders.Dtos
{
    public sealed class OrderItemDto
    {
        public Guid Id { get; set; }
        public ServiceType ServiceType { get; set; }
        public string? Title { get; set; }
        public string? Subtitle { get; set; }
        public int Status { get; set; }
        public int Progress { get; set; }
        public int TotalPiastres { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}