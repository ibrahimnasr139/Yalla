using Application.Contracts.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Notifications.Commands.DeleteDeviceToken
{
    internal sealed class DeleteDeviceTokenCommandHandler : IRequestHandler<DeleteDeviceTokenCommand, OneOf<string, Error>>
    {
        private readonly IDevicePushTokenRepository _devicePushTokenRepository;
        private readonly IPassengerRepository _passengerRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        public DeleteDeviceTokenCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            IPassengerRepository passengerRepository, IUnitOfWork unitOfWork, IDevicePushTokenRepository devicePushTokenRepository)
        {
            _devicePushTokenRepository = devicePushTokenRepository;
            _passengerRepository = passengerRepository;
            _currentUser = currentUser;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
        }
        public async Task<OneOf<string, Error>> Handle(DeleteDeviceTokenCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            var passenger = await _passengerRepository.GetPassengerByUserIdAsync(userId, cancellationToken);
            if (passenger is null)
                return PassengerErrors.PassengerNotFound;

            var device = await _devicePushTokenRepository.GetDevicePushTokenAsync(request.Token, userId, cancellationToken);
            if (device is null)
                return DeviceErrors.DeviceNotFond;

            await _devicePushTokenRepository.RemveDevicePushTokenAsync(device, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);
            return ResponseConstants.DevicePushTokenDeleted;
        }
    }
}