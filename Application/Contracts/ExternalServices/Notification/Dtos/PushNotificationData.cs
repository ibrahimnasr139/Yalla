namespace Application.Contracts.ExternalServices.Notification.Dtos
{
    public sealed class PushNotificationData
    {
        public NotificationType Type { get; set; }
        public Guid OrderId { get; set; }
    }
}