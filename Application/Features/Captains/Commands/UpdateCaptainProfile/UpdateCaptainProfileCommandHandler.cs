using Application.Contracts.Repositories;
using Application.Features.Captains.Dtos;
using Microsoft.AspNetCore.Identity;
using System.Net;

namespace Application.Features.Captains.Commands.UpdateCaptainProfile
{
    internal sealed class UpdateCaptainProfileCommandHandler : IRequestHandler<UpdateCaptainProfileCommand, OneOf<CaptainProfileDto, Error>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICaptainRepository _captainRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public UpdateCaptainProfileCommandHandler(UserManager<ApplicationUser> userManager, ICurrentUser currentUser,
            IMapper mapper, ICaptainRepository captainRepository, IUnitOfWork unitOfWork)
        {
            _captainRepository = captainRepository;
            _userManager = userManager;
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<OneOf<CaptainProfileDto, Error>> Handle(UpdateCaptainProfileCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            var currentProfile = await _captainRepository.GetCaptainProfileAsync(user.Id, cancellationToken);
            if (currentProfile is null)
                return CaptainErrors.CaptainNotFound;

            if (request.Email is not null)
            {
                var result = await _userManager.SetEmailAsync(user, request.Email);
                if (!result.Succeeded)
                {
                    var message = string.Join(", ", result.Errors.Select(e => e.Description));
                    return new Error("User.EmailUpdateFailed", message, HttpStatusCode.BadRequest);
                }
            }

            _mapper.Map(request, user);
            await _unitOfWork.SaveAsync(cancellationToken);
            return await _captainRepository.GetCaptainProfileAsync(user.Id, cancellationToken);
        }
    }
}