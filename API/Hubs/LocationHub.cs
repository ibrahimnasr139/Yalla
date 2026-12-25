using API.Hubs.Common;
using Application.Constants;
using Application.Features.Captains.Commands.UpdateLocation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace API.Hubs
{
    [Authorize(Roles = $"{RoleConstants.CAPTAIN},{RoleConstants.PASSENGER}")]
    public sealed class LocationHub : Hub
    {
        private readonly ISender _sender;
        private readonly ILogger<LocationHub> _logger;

        public LocationHub(ISender sender, ILogger<LocationHub> logger)
        {
            _sender = sender;
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier;
            var connectionId = Context.ConnectionId;

            _logger.LogWarning(
                "SignalR connection established. UserId: {UserId}, ConnectionId: {ConnectionId}, IsAuthenticated: {IsAuthenticated}",
                userId,
                connectionId,
                Context.User?.Identity?.IsAuthenticated);

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.UserIdentifier;
            var connectionId = Context.ConnectionId;

            if (exception is not null)
            {
                _logger.LogWarning(
                    exception,
                    "SignalR connection disconnected unexpectedly. UserId: {UserId}, ConnectionId: {ConnectionId}",
                    userId,
                    connectionId);
            }
            else
            {
                _logger.LogWarning(
                    "SignalR connection disconnected. UserId: {UserId}, ConnectionId: {ConnectionId}",
                    userId,
                    connectionId);
            }

            await base.OnDisconnectedAsync(exception);
        }
        [Authorize(Roles = RoleConstants.CAPTAIN)]
        public async Task<HubResponse<Unit>> LocationUpdate(double latitude, double longitude, double heading, double? speed)
        {
            var result = await _sender.Send(new UpdateLocationCommand(latitude, longitude, heading, speed), Context.ConnectionAborted);
            return result.Match
            (
                success => new HubResponse<Unit> { Success = true },
                error => new HubResponse<Unit> { Success = false, Error = error.Message }
            );
        }
    }
}