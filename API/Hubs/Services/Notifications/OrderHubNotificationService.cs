using Application.Contracts.Notifications;
using Application.Features.Captains.Dtos;
using Microsoft.AspNetCore.SignalR;

namespace API.Hubs.Services.Notifications
{
    public sealed class OrderHubNotificationService : IOrderHubNotificationService
    {
        private readonly IHubContext<OrderHub> _hubContext;
        public OrderHubNotificationService(IHubContext<OrderHub> hubContext)
        {
            _hubContext = hubContext;
        }
        public async Task SendNewOrderRequestAsync(Guid captainId, OpenOfferDto offer, CancellationToken cancellationToken)
        {
            var groupName = OrderHubGroups.Captain(captainId);
            await _hubContext.Clients.Group(groupName).SendAsync("NewOrderRequest", offer, cancellationToken);
        }
    }
}