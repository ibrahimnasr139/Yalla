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
    }
}