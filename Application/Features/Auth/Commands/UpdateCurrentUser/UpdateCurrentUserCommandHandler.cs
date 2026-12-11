using Application.Contracts.Repositories;
using Application.Features.Auth.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Auth.Commands.UpdateCurrentUser
{
    internal sealed class UpdateCurrentUserCommandHandler : IRequestHandler<UpdateCurrentUserCommand, OneOf<UserDto, Error>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPassengerRepository _passengerRepository;
        private readonly ICaptainRepository _captainRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public UpdateCurrentUserCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            IPassengerRepository passengerRepository, ICaptainRepository captainRepository, IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _passengerRepository = passengerRepository;
            _captainRepository = captainRepository;
            _currentUser = currentUser;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<OneOf<UserDto, Error>> Handle(UpdateCurrentUserCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var userRole = _currentUser.Role;
            if (userRole is not (Role.PASSENGER or Role.CAPTAIN))
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            Passenger? passenger = null;
            Captain? captain = null;

            if (userRole is Role.PASSENGER)
            {
                passenger = await _passengerRepository.GetPassengerByUserIdAsync(userId, cancellationToken);
                if (passenger is null)
                    return PassengerErrors.PassengerNotFound;
            }
            else if (userRole is Role.CAPTAIN)
            {
                captain = await _captainRepository.GetCaptainByUserIdAsync(userId, cancellationToken);
                if (captain is null)
                    return CaptainErrors.CaptainNotFound;
            }

            _mapper.Map(request, user);
            await _unitOfWork.SaveAsync(cancellationToken);

            var result = _mapper.Map<UserDto>(user);
            result.Role = userRole;

            if (passenger is not null)
                _mapper.Map(passenger, result);

            if (captain is not null)
                _mapper.Map(captain, result);

            return result;
        }
    }
}