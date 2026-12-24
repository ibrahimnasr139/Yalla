using Application.Contracts.Repositories;
using Application.Features.Captains.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Captains.Commands.UpdateCaptainAvailability
{
    internal sealed class UpdateCaptainAvailabilityCommandHandler : IRequestHandler<UpdateCaptainAvailabilityCommand, OneOf<CaptainAvailabilityDto, Error>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICaptainRepository _captainRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        public UpdateCaptainAvailabilityCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            ICaptainRepository captainRepository, IUnitOfWork unitOfWork)
        {
            _captainRepository = captainRepository;
            _currentUser = currentUser;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
        }
        public async Task<OneOf<CaptainAvailabilityDto, Error>> Handle(UpdateCaptainAvailabilityCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            var captain = await _captainRepository.GetCaptainByUserIdAsync(userId, cancellationToken);
            if (captain is null)
                return CaptainErrors.CaptainNotFound;

            if (!captain.IsVerified)
                return CaptainErrors.CaptainNotVerified;

            if (captain.Vehicle is null)
                return CpatainVehicleErrors.VehicleNotFound;

            if (captain.Vehicle.VerificationStatus is not VerificationStatus.VERIFIED)
                return CpatainVehicleErrors.CaptainVehicleNotVerified;

            captain.AvailabilityStatus = request.Online ? AvailabilityStatus.ONLINE : AvailabilityStatus.OFFLINE;
            captain.AvailabilityChangedAt = DateTime.UtcNow;
            await _unitOfWork.SaveAsync(cancellationToken);
            return new CaptainAvailabilityDto { IsOnline = request.Online };
        }
    }
}