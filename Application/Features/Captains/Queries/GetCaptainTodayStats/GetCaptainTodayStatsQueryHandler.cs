using Application.Contracts.Repositories;
using Application.Features.Captains.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Captains.Queries.GetCaptainTodayStats
{
    internal sealed class GetCaptainTodayStatsQueryHandler : IRequestHandler<GetCaptainTodayStatsQuery, OneOf<CaptainTodayStatsDto, Error>>
    {
        private readonly IOrderFinancialRepository _orderFinancialRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICaptainRepository _captainRepository;
        private readonly ICurrentUser _currentUser;
        public GetCaptainTodayStatsQueryHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            ICaptainRepository captainRepository, IOrderFinancialRepository orderFinancialRepository)
        {
            _orderFinancialRepository = orderFinancialRepository;
            _captainRepository = captainRepository;
            _currentUser = currentUser;
            _userManager = userManager;
        }
        public async Task<OneOf<CaptainTodayStatsDto, Error>> Handle(GetCaptainTodayStatsQuery request, CancellationToken cancellationToken)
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

            return await _orderFinancialRepository.GetCaptainTodayStatsAsync(captain.Id, cancellationToken);
        }
    }
}