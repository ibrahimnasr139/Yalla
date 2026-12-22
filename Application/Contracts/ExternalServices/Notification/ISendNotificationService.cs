using Application.Contracts.ExternalServices.Notification.Dtos;

namespace Application.Contracts.ExternalServices.Notification
{
    public interface ISendNotificationService
    {
        Task<PushNotificationResponse> SendNotificationAsync(PushNotificationRequest notificationRequest, CancellationToken cancellationToken);
    }
}