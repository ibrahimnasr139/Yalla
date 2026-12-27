namespace Application.Features.Orders.Dtos
{
    public sealed class AcceptOrderDto
    {
        public Guid OrderId { get; set; }
        public CaptainOfferStatus Status { get; set; } = CaptainOfferStatus.ACCEPTED;
        public DateTime AcceptedAt { get; set; } = DateTime.UtcNow;
    }
}