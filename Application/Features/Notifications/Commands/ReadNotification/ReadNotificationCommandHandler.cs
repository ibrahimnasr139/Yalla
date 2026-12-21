using Application.Contracts.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Notifications.Commands.ReadNotification
{
    internal sealed class ReadNotificationCommandHandler : IRequestHandler<ReadNotificationCommand, OneOf<string, Error>>
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUser _currentUser;
        public ReadNotificationCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
            _currentUser = currentUser;
            _userManager = userManager;
        }
        public async Task<OneOf<string, Error>> Handle(ReadNotificationCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            var updated = await _notificationRepository.ReadNotificationAsync(userId, request.NotificationId, cancellationToken);
            if (updated == 0)
                return NotificationErrors.NotificationNotFound;

            return ResponseConstants.ReadNotification;
        }
    }
}