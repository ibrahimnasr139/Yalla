using Application.Contracts.Repositories;
using Application.Features.Notifications.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Notifications.Commands.UpdateNotificationSettings
{
    internal sealed class UpdateNotificationSettingsCommandHandler : IRequestHandler<UpdateNotificationSettingsCommand, OneOf<NotificationSettingsDto, Error>>
    {
        private readonly INotificationSettingRepository _notificationSettingRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public UpdateNotificationSettingsCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            INotificationSettingRepository notificationSettingRepository, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _notificationSettingRepository = notificationSettingRepository;
            _currentUser = currentUser;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<OneOf<NotificationSettingsDto, Error>> Handle(UpdateNotificationSettingsCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            var notificationSetting = await _notificationSettingRepository.GetNotificationSettingsByUserIdAsync(userId, cancellationToken);

            _mapper.Map(request, notificationSetting);
            await _unitOfWork.SaveAsync(cancellationToken);
            return await _notificationSettingRepository.GetNotificationSettingsAsync(userId, cancellationToken);
        }
    }
}