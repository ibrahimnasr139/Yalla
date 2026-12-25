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
        public LocationHub(ISender sender)
        {
            _sender = sender;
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