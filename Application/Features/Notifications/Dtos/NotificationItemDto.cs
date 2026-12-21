namespace Application.Features.Notifications.Dtos
{
    public sealed class NotificationItemDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = default!;
        public string Body { get; set; } = default!;
        public bool IsRead { get; set; }
        public NotificationType Type { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ReadAt { get; set; }
        public Guid OrderId { get; set; }
    }
}