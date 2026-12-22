namespace Application.Features.Notifications.Commands.ReadNotification
{
    public sealed record ReadNotificationCommand(Guid NotificationId) : IRequest<OneOf<string, Error>>;
}