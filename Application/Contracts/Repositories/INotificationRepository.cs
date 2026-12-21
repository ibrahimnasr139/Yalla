using Application.Features.Notifications.Dtos;

namespace Application.Contracts.Repositories
{
    public interface INotificationRepository
    {
        public Task<NotificationDto?> GetNotificationsAsync(string userId, Guid? cursor, int? limit, CancellationToken cancellationToken);
        public Task<int> GetUnReadCountNotificationAsync(string userId, CancellationToken cancellationToken);   
    }
}