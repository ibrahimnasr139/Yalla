namespace Application.Features.Notifications.Commands.ReadNotification
{
    public sealed record ReadNotificationCommand : IRequest<OneOf<string, Error>>;
}