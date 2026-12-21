namespace Application.Features.Notifications.Commands.ReadAllNotification
{
    public sealed record class ReadAllNotificationCommand : IRequest<OneOf<string, Error>>;
}