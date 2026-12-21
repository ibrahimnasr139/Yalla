using Application.Features.Notifications.Dtos;

namespace Infrastructure.Repositories
{
    internal sealed class NotificationSettingRepository : INotificationSettingRepository
    {
        private readonly AppDbContext _context;
        public NotificationSettingRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateNotificationSettingAsync(NotificationSetting notificationSetting, CancellationToken cancellationToken)
        {
            await _context.NotificationSettings.AddAsync(notificationSetting, cancellationToken);
        }
        public async Task<NotificationSettingsDto> GetNotificationSettingsAsync(string userId, CancellationToken cancellationToken)
        {
            var result = await _context.NotificationSettings.AsNoTracking()
                .Where(ns => ns.UserId == userId)
                .Select(ns => new NotificationSettingsDto
                {
                    Promos = ns.Promos,
                    Chat = ns.Chat,
                    Orders = ns.Orders
                }).FirstOrDefaultAsync(cancellationToken);
            return result!;
        }
    }
}