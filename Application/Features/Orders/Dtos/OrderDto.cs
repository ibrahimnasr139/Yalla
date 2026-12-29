using Application.Features.Captains.Dtos;

namespace Application.Features.Orders.Dtos
{
    public sealed class OrderDto
    {
        public Guid Id { get; set; }
        public string OrderNumber { get; set; } = default!;
        public ServiceType ServiceType { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Title { get; set; } = default!;
        public string? Store { get; set; }
        public PickupDto Pickup { get; set; } = default!;
        public PickupDto Destination { get; set; } = default!;
        public List<DeliveryItemDto>? Items { get; set; }
        public DeliveryReceiptDto? DeliveryReceipt { get; set; }
        public CaptainDto? Captain { get; set; }
        public string? CancelReason { get; set; }
        public FareDto Fare { get; set; } = default!;
        public List<OrderPaymentDto> Payments { get; set; } = [];
        public int MyRating { get; set; }
        public bool CanRate { get; set; }
        public bool CanReorder { get; set; }
    }
}