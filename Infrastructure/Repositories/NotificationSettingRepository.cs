using Application.Features.Notifications.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace Infrastructure.Repositories
{
    internal sealed class NotificationSettingRepository : INotificationSettingRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public NotificationSettingRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task CreateNotificationSettingAsync(NotificationSetting notificationSetting, CancellationToken cancellationToken)
        {
            await _context.NotificationSettings.AddAsync(notificationSetting, cancellationToken);
        }
        public async Task<NotificationSetting> GetNotificationSettingsByUserIdAsync(string userId, CancellationToken cancellationToken)
        {
            var result = await _context.NotificationSettings.FirstOrDefaultAsync(ns => ns.UserId == userId, cancellationToken);
            return result!;
        }
        public async Task<NotificationSettingsDto> GetNotificationSettingsAsync(string userId, CancellationToken cancellationToken)
        {
            var result = await _context.NotificationSettings
                .AsNoTracking()
                .Where(ns => ns.UserId == userId)
                .ProjectTo<NotificationSettingsDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
            return result!;
        }
    }
}