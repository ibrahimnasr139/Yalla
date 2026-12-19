namespace Application.Contracts.ExternalServices.Notification.Dtos
{
    public sealed class PushNotificationResponse
    {
        public List<PushTicket> Data { get; set; } = [];
    }
}