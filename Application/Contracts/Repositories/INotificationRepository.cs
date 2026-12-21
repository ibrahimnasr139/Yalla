using Application.Features.Notifications.Dtos;

namespace Application.Contracts.Repositories
{
    public interface INotificationRepository
    {
        Task<NotificationDto?> GetNotificationsAsync(string userId, Guid? cursor, int? limit, CancellationToken cancellationToken);
        Task<int> GetUnReadCountNotificationAsync(string userId, CancellationToken cancellationToken);
        Task<int> ReadNotificationAsync(string userId, Guid notificationId, CancellationToken cancellationToken);
        Task<int> ReadAllNotificationAsync(string userId, CancellationToken cancellationToken);
    }
}