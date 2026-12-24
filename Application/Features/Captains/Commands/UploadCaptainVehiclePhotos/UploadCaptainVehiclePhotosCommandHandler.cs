using Application.Contracts.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Captains.Commands.UploadCaptainVehiclePhotos
{
    internal sealed class UploadCaptainVehiclePhotosCommandHandler : IRequestHandler<UploadCaptainVehiclePhotosCommand, OneOf<string, Error>>
    {
        private readonly ICaptainVehiclePhotoRepository _captainVehiclePhotoRepository;
        private readonly IFileUploadRepository _fileUploadRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICaptainRepository _captainRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public UploadCaptainVehiclePhotosCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            ICaptainRepository captainRepository, IFileUploadRepository fileUploadRepository, IUnitOfWork unitOfWork,
            ICaptainVehiclePhotoRepository captainVehiclePhotoRepository, IMapper mapper)
        {
            _captainVehiclePhotoRepository = captainVehiclePhotoRepository;
            _fileUploadRepository = fileUploadRepository;
            _captainRepository = captainRepository;
            _currentUser = currentUser;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<OneOf<string, Error>> Handle(UploadCaptainVehiclePhotosCommand request, CancellationToken cancellationToken)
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

            var file = await _fileUploadRepository.GetFileByIdAsync(request.FileId, userId, cancellationToken);
            if (file is null)
                return FileErrors.FileNotFound;

            var previousphotos = await _captainVehiclePhotoRepository.GetCaptainVehiclePhotosByTypeAsync(captain.Vehicle.Id, request.PhotoType, cancellationToken);

            var hasOpenReplacement = previousphotos
                .Any(d => d.SupersededAt is null && (d.VerificationStatus == VerificationStatus.PENDING ||
                    d.VerificationStatus == VerificationStatus.UNDER_REVIEW));
            if (hasOpenReplacement)
                return CpatainVehiclePhotoErrors.ReplacementAlreadyOpen;

            var currentPhoto = previousphotos
              .Where(d => (d.VerificationStatus == VerificationStatus.VERIFIED ||
                    d.VerificationStatus == VerificationStatus.REJECTED) && d.SupersededAt is null)
                .OrderByDescending(d => d.CreatedAt)
                .FirstOrDefault();

            var newCaptainVehiclePhoto = _mapper.Map<CaptainVehiclePhoto>(request);
            newCaptainVehiclePhoto.VehicleId = captain.Vehicle.Id;
            newCaptainVehiclePhoto.ReplacesPhotoId = currentPhoto?.Id;
            newCaptainVehiclePhoto.SupersededAt = currentPhoto is not null ? DateTime.UtcNow : null;

            await _captainVehiclePhotoRepository.CreateCaptainVehiclePhotoAsync(newCaptainVehiclePhoto, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);
            return ResponseConstants.CaptainVehiclePhotoUploaded;
        }
    }
}