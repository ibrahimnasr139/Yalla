using Application.Features.Notifications.Dtos;

namespace Application.Contracts.Repositories
{
    public interface INotificationSettingRepository
    {
        Task CreateNotificationSettingAsync(NotificationSetting notificationSetting, CancellationToken cancellationToken);
        Task<NotificationSettingsDto> GetNotificationSettingsAsync(string userId, CancellationToken cancellationToken);
    }
}