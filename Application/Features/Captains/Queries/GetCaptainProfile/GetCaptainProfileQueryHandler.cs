using Application.Contracts.Repositories;
using Application.Features.Captains.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Captains.Queries.GetCaptainProfile
{
    internal sealed class GetCaptainProfileQueryHandler : IRequestHandler<GetCaptainProfileQuery, OneOf<CaptainProfileDto, Error>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICaptainRepository _captainRepository;
        private readonly ICurrentUser _currentUser;

        public GetCaptainProfileQueryHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            ICaptainRepository captainRepository)
        {
            _captainRepository = captainRepository;
            _currentUser = currentUser;
            _userManager = userManager;
        }
        public async Task<OneOf<CaptainProfileDto, Error>> Handle(GetCaptainProfileQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            var userRole = _currentUser.Role;
            if (userId is null || userRole is not (Role.PASSENGER or Role.CAPTAIN))
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            return await _captainRepository.GetCaptainProfileAsync(userId, cancellationToken);
        }
    }
}