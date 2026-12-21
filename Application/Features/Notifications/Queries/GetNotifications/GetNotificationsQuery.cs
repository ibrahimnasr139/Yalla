using Application.Features.Notifications.Dtos;

namespace Application.Features.Notifications.Queries.GetNotifications
{
    public sealed record GetNotificationsQuery(Guid? Cursor, int? Limit) : IRequest<OneOf<NotificationDto, Error>>;
}