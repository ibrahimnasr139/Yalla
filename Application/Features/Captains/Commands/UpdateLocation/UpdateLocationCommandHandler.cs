using Application.Contracts.Geographic;
using Application.Contracts.Repositories;
using Application.Features.Captains.Dtos;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Captains.Commands.UpdateLocation
{
    internal sealed class UpdateLocationCommandHandler : IRequestHandler<UpdateLocationCommand, OneOf<Unit, Error>>
    {
        private readonly ICaptainLocationIndexService _captainLocationIndexService;
        private readonly IOrderAssignmentRepository _orderAssignmentRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICaptainRepository _captainRepository;
        private readonly IH3SearchService _h3SearchService;
        private readonly ICurrentUser _currentUser;
        public UpdateLocationCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
             ICaptainRepository captainRepository, IH3SearchService h3SearchService, ICaptainLocationIndexService captainLocationIndexService,
             IOrderAssignmentRepository orderAssignmentRepository)
        {
            _captainLocationIndexService = captainLocationIndexService;
            _orderAssignmentRepository = orderAssignmentRepository;
            _captainRepository = captainRepository;
            _h3SearchService = h3SearchService;
            _currentUser = currentUser;
            _userManager = userManager;
        }
        public async Task<OneOf<Unit, Error>> Handle(UpdateLocationCommand request, CancellationToken cancellationToken)
        {
            if (!(ValidLocationHelper.IsValidLocation(request.Latitude, request.Longitude)))
                return OrderErrors.InvalidPickupLocation;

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

            //var hasOpenOffers = await _orderCaptainOfferRepository.CaptainHasOrderOffer(captain.Id, cancellationToken);
            //if (hasOpenOffers)
            //    return CaptainErrors.CaptainHasOpenOffers;

            var captainHasActiveAssignment = await _orderAssignmentRepository.CaptainHasActiveAssignmentAsync(captain.Id, cancellationToken);
            if (captainHasActiveAssignment)
                return CaptainErrors.CaptainHasActiveAssignment;

            var captainLocation = new CaptainLocationDto
            {
                CaptainId = captain.Id,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                Heading = request.Heading,
                Speed = request.Speed,
                H3CellId = _h3SearchService.GetCellId(request.Latitude, request.Longitude, 9)
            };
            var isUpdated = await _captainLocationIndexService.UpdateCaptainLocationAsync(captain.Id, captainLocation, cancellationToken);
            if (!isUpdated)
                return CaptainErrors.LocationUpdateRejected;

            return Unit.Value;
        }
    }
}