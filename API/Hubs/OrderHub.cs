using Application.Constants;
using Application.Contracts.Repositories;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;

namespace API.Hubs
{
    [Authorize(Roles = $"{RoleConstants.CAPTAIN},{RoleConstants.PASSENGER}")]
    public sealed class OrderHub : Hub
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPassengerRepository _passengerRepository;
        private readonly ICaptainRepository _captainRepository;
        private readonly IOrderRepository _orderRepository;
        public OrderHub(UserManager<ApplicationUser> userManager, IPassengerRepository passengerRepository,
            ICaptainRepository captainRepository, IOrderRepository orderRepository)
        {
            _passengerRepository = passengerRepository;
            _captainRepository = captainRepository;
            _orderRepository = orderRepository;
            _userManager = userManager;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier;
            if (userId is null)
            {
                Context.Abort();
                return;
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null || !user.IsActive)
            {
                Context.Abort();
                return;
            }

            if (Context.User?.IsInRole(RoleConstants.CAPTAIN) == true)
            {
                var captain = await _captainRepository.GetCaptainByUserIdAsync(userId, Context.ConnectionAborted);
                if (captain is null)
                {
                    Context.Abort();
                    return;
                }
                await Groups.AddToGroupAsync(Context.ConnectionId, OrderHubGroups.Captain(captain.Id), Context.ConnectionAborted);
            }

            await base.OnConnectedAsync();
        }
        public async Task JoinOrderGroup(Guid orderId)
        {
            var userId = Context.UserIdentifier;
            if (userId is null || orderId == Guid.Empty)
                throw new HubException("You are not authorized to join this order group.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null || !user.IsActive)
                throw new HubException("You are not authorized to join this order group.");

            var cancellationToken = Context.ConnectionAborted;
            var canJoin = false;
            if (Context.User?.IsInRole(RoleConstants.CAPTAIN) == true)
            {
                var captain = await _captainRepository.GetCaptainByUserIdAsync(userId, cancellationToken);
                canJoin = captain is not null && await _orderRepository.IsCaptainAssignedToOrderAsync(orderId, captain.Id, cancellationToken);
            }
            else if (Context.User?.IsInRole(RoleConstants.PASSENGER) == true)
            {
                var passenger = await _passengerRepository.GetPassengerByUserIdAsync(userId, cancellationToken);
                canJoin = passenger is not null && await _orderRepository.IsPassengerOrderAsync(orderId, passenger.Id, cancellationToken);
            }
            if (!canJoin)
                throw new HubException("You are not authorized to join this order group.");

            await Groups.AddToGroupAsync(Context.ConnectionId, OrderHubGroups.Order(orderId), cancellationToken);
        }
    }
}