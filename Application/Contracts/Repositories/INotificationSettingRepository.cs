namespace Application.Contracts.Repositories
{
    public interface INotificationSettingRepository
    {
        Task CreateNotificationSettingAsync(NotificationSetting notificationSetting, CancellationToken cancellationToken);
    }
}