using Application.Contracts.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Notifications.Commands.CreateDeviceToken
{
    internal sealed class CreateDeviceTokenCommandHandler : IRequestHandler<CreateDeviceTokenCommand, OneOf<string, Error>>
    {
        private readonly IDevicePushTokenRepository _devicePushTokenRepository;
        private readonly IPassengerRepository _passengerRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateDeviceTokenCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            IPassengerRepository passengerRepository, IUnitOfWork unitOfWork, IMapper mapper,
            IDevicePushTokenRepository devicePushTokenRepository)
        {
            _devicePushTokenRepository = devicePushTokenRepository;
            _passengerRepository = passengerRepository;
            _currentUser = currentUser;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<OneOf<string, Error>> Handle(CreateDeviceTokenCommand request, CancellationToken cancellationToken)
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

            var newPushToken = _mapper.Map<DevicePushToken>(request);
            await _devicePushTokenRepository.CreateDevicePushTokenAsync(newPushToken, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);
            return ResponseConstants.DevicePushTokenCreated;
        }
    }
}