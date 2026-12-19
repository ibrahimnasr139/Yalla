namespace Application.Features.Notifications.Commands.DeleteDeviceToken
{
    public sealed record DeleteDeviceTokenCommand(string Token) : IRequest<OneOf<string, Error>>;
}