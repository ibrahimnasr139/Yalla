using Application.Features.Captains.Dtos;

namespace Application.Contracts.Notifications
{
    public interface IOrderHubNotificationService
    {
        Task SendNewOrderRequestAsync(Guid captainId, OpenOfferDto offer, CancellationToken cancellationToken);
    }
}