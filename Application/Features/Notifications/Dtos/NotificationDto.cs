namespace Application.Features.Notifications.Dtos
{
    public sealed class NotificationDto
    {
        public List<NotificationItemDto> Items { get; set; } = [];
        public Guid? NextCursor { get; set; }
        public int UnreadCount { get; set; }
    }
}