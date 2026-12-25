using API.Hubs.Common;
using Application.Constants;
using Application.Features.Captains.Dtos;
using Application.Features.Captains.Queries.GetOpenOffers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace API.Hubs
{
    [Authorize(Roles = $"{RoleConstants.CAPTAIN},{RoleConstants.PASSENGER}")]
    public sealed class OrderHub : Hub
    {
        private readonly ISender _sender;
        public OrderHub(ISender sender)
        {
            _sender = sender;
        }
        public async Task<HubResponse<List<OpenOfferDto>>> NewOrderRequest()
        {
            var result = await _sender.Send(new GetOpenOffersQuery(), Context.ConnectionAborted);
            return result.Match
            (
                success => new HubResponse<List<OpenOfferDto>> { Success = true, Data = success },
                error => new HubResponse<List<OpenOfferDto>> { Success = false, Error = error.Message }
            );
        }
    }
}