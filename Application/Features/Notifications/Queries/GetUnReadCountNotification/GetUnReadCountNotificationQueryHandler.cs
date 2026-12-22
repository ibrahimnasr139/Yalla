using Application.Contracts.Repositories;
using Application.Features.Notifications.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Notifications.Queries.GetUnReadCountNotification
{
    internal sealed class GetUnReadCountNotificationQueryHandler : IRequestHandler<GetUnReadCountNotificationQuery, OneOf<UnReadCountNotificationDto, Error>>
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUser _currentUser;
        public GetUnReadCountNotificationQueryHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
            _currentUser = currentUser;
            _userManager = userManager;
        }
        public async Task<OneOf<UnReadCountNotificationDto, Error>> Handle(GetUnReadCountNotificationQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            return new UnReadCountNotificationDto { Count = await _notificationRepository.GetUnReadCountNotificationAsync(userId, cancellationToken) }; 
        }
    }
}