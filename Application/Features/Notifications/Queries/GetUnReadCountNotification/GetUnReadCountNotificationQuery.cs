using Application.Features.Notifications.Dtos;

namespace Application.Features.Notifications.Queries.GetUnReadCountNotification
{
    public sealed record GetUnReadCountNotificationQuery : IRequest<OneOf<UnReadCountNotificationDto, Error>>;
}