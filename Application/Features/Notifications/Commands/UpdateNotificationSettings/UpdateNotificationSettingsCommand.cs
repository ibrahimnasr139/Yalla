using Application.Features.Notifications.Dtos;

namespace Application.Features.Notifications.Commands.UpdateNotificationSettings
{
    public sealed record UpdateNotificationSettingsCommand(bool Orders, bool Chat, bool Promos) : IRequest<OneOf<NotificationSettingsDto, Error>>;
}