using Application.Features.Notifications.Dtos;

namespace Application.Features.Notifications.Queries.GetNotificationSettings
{
    public sealed record GetNotificationSettingsQuery : IRequest<OneOf<NotificationSettingsDto, Error>>;
}