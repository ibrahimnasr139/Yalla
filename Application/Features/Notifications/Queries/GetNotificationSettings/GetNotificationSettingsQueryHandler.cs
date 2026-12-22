using Application.Contracts.Repositories;
using Application.Features.Notifications.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Notifications.Queries.GetNotificationSettings
{
    internal sealed class GetNotificationSettingsQueryHandler : IRequestHandler<GetNotificationSettingsQuery, OneOf<NotificationSettingsDto, Error>>
    {
        private readonly INotificationSettingRepository _notificationSettingRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUser _currentUser;
        public GetNotificationSettingsQueryHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            INotificationSettingRepository notificationSettingRepository)
        {
            _notificationSettingRepository = notificationSettingRepository;
            _currentUser = currentUser;
            _userManager = userManager;
        }
        public async Task<OneOf<NotificationSettingsDto, Error>> Handle(GetNotificationSettingsQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            return await _notificationSettingRepository.GetNotificationSettingsAsync(userId, cancellationToken);
        }
    }
}