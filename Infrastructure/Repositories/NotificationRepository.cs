using Application.Features.Captains.Dtos;
using Application.Features.Notifications.Dtos;
using AutoMapper;
using Microsoft.AspNetCore.SignalR;

namespace Infrastructure.Repositories
{
    internal sealed class NotificationRepository : INotificationRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public NotificationRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<NotificationDto?> GetNotificationsAsync(string userId, Guid? cursor, int? limit, CancellationToken cancellationToken)
        {
            var query = _context.Notifications.AsNoTracking().Where(n => n.UserId == userId).AsQueryable();

            var Cursor = cursor is not null ? cursor.Value : Guid.Empty;
            var Limit = limit is not null ? limit.Value : 20;

            var notifications = await query.Where(n => n.Id < Cursor)
               .OrderByDescending(n => n.Id)
               .Take(Limit + 1)
               .ToListAsync(cancellationToken);

            var data = _mapper.Map<List<NotificationItemDto>>(notifications);

            return new NotificationDto
            {
                Items = data,
                NextCursor = data.LastOrDefault()?.Id,
                UnreadCount = notifications.Count(n => !n.IsRead)
            };
        }
        public async Task<int> GetUnReadCountNotificationAsync(string userId, CancellationToken cancellationToken)
        {
            return await _context.Notifications.AsNoTracking()
                .Where(n => n.UserId == userId && !n.IsRead)
                .CountAsync(cancellationToken);
        }
        public async Task<int> ReadNotificationAsync(string userId, Guid notificationId, CancellationToken cancellationToken)
        {
            return await _context.Notifications.Where(n => n.Id == notificationId && n.UserId == userId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(n => n.IsRead, true)
                    .SetProperty(n => n.ReadAt, DateTime.UtcNow),
                    cancellationToken
                );
        }
        public async Task<int> ReadAllNotificationAsync(string userId, CancellationToken cancellationToken)
        {
            return await _context.Notifications.Where(n => n.UserId == userId)
                          .ExecuteUpdateAsync(setters => setters
                              .SetProperty(n => n.IsRead, true)
                              .SetProperty(n => n.ReadAt, DateTime.UtcNow),
                              cancellationToken
                          );
        }
        
    }
}