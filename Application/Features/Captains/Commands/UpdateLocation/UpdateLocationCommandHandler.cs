using Application.Contracts.Repositories;
using Application.Features.Captains.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Captains.Commands.UpdateLocation
{
    internal sealed class UpdateLocationCommandHandler : IRequestHandler<UpdateLocationCommand, OneOf<Unit, Error>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICaptainRepository _captainRepository;
        private readonly ICurrentUser _currentUser;
        private readonly HybridCache _hybridCache;
        public UpdateLocationCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
             ICaptainRepository captainRepository, HybridCache hybridCache)
        {
            _captainRepository = captainRepository;
            _hybridCache = hybridCache;
            _currentUser = currentUser;
            _userManager = userManager;
        }
        public async Task<OneOf<Unit, Error>> Handle(UpdateLocationCommand request, CancellationToken cancellationToken)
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

            if (captain.AvailabilityStatus is not AvailabilityStatus.ONLINE)
                return CaptainErrors.CaptainNotOnline;

            if (captain.Vehicle is null)
                return CpatainVehicleErrors.VehicleNotFound;

            if (captain.Vehicle.VerificationStatus is not VerificationStatus.VERIFIED)
                return CpatainVehicleErrors.CaptainVehicleNotVerified;

            var captainLocation = new CaptainLocationDto
            {
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                Heading = request.Heading,
                Speed = request.Speed,
                UpdatedAt = DateTimeOffset.UtcNow
            };
            var cacheKey = $"{CacheKeysConstants.CaptainLocationKey}:{captain.Id}";
            await _hybridCache.SetAsync(cacheKey, captainLocation, new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromSeconds(30)
            }, cancellationToken: cancellationToken);

            return Unit.Value;
        }
    }
}