using Application.Features.Notifications.Dtos;

namespace Application.Features.Notifications.Commands.CreateDeviceToken
{
    public sealed record CreateDeviceTokenCommand(string Token, DeviceDto Device) : IRequest<OneOf<string, Error>>;
}