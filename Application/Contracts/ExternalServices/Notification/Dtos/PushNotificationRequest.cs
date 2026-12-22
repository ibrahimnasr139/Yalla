namespace Application.Contracts.ExternalServices.Notification.Dtos
{
    public sealed class PushNotificationRequest
    {
        public string To { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string Body { get; set; } = default!;
        public PushNotificationData Data { get; set; } = new();
        public string ChannelId { get; set; } = default!;
        public string Sound { get; set; } = default!;
    }
}