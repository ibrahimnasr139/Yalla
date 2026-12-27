using Application.Common;
using Application.Constants;
using Application.Contracts.Repositories;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace API.Hubs
{
    [Authorize(Roles = $"{RoleConstants.CAPTAIN}")]
    public sealed class OrderHub : Hub
    {
        private readonly ICaptainRepository _captainRepository;
        private readonly ICurrentUser _currentUser;
        private readonly ISender _sender;
        public OrderHub(ISender sender, ICurrentUser currentUser, ICaptainRepository captainRepository)
        {
            _captainRepository = captainRepository;
            _currentUser = currentUser;
            _sender = sender;
        }
        public override async Task OnConnectedAsync()
        {
            var userId = _currentUser.UserId;
            if (userId is null)
            {
                Context.Abort();
                return;
            }
            var captain = await _captainRepository.GetCaptainByUserIdAsync(userId, Context.ConnectionAborted);
            if (captain is null)
            {
                Context.Abort();
                return;
            }
            var groupName = $"captain:{captain.Id}";
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName, Context.ConnectionAborted);
            await base.OnConnectedAsync();
        }
    }
}