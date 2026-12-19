namespace Application.Contracts.ExternalServices.Notification.Dtos
{
    public sealed class PushTicket
    {
        public string Status { get; set; } = default!;
        public string? Id { get; set; }
        public string? Message { get; set; }
        public PushErrorDetails? Details { get; set; }
    }
}