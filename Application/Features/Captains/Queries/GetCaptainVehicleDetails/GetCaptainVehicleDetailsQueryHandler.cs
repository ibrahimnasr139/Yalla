using Application.Contracts.Repositories;
using Application.Features.Captains.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Captains.Queries.GetCaptainVehicleDetails
{
    internal sealed class GetCaptainVehicleDetailsQueryHandler : IRequestHandler<GetCaptainVehicleDetailsQuery, OneOf<CaptainVehicleDetailsDto, Error>>
    {
        private readonly ICaptainVehicleRepository _captainVehicleRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICaptainRepository _captainRepository;
        private readonly ICurrentUser _currentUser;
        public GetCaptainVehicleDetailsQueryHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            ICaptainRepository captainRepository, ICaptainVehicleRepository captainVehicleRepository)
        {
            _captainVehicleRepository = captainVehicleRepository;
            _captainRepository = captainRepository;
            _currentUser = currentUser;
            _userManager = userManager;
        }
        public async Task<OneOf<CaptainVehicleDetailsDto, Error>> Handle(GetCaptainVehicleDetailsQuery request, CancellationToken cancellationToken)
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

            return await _captainVehicleRepository.GetCaptainVehicleDetailsAsync(captain.Id, cancellationToken);
        }
    }
}