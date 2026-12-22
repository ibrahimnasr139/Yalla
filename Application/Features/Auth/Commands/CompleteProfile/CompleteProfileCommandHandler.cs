using Application.Common.Options;
using Application.Contracts.Repositories;
using Application.Features.Auth.Dtos;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Application.Features.Auth.Commands.CompleteProfile
{
    internal sealed class CompleteProfileCommandHandler : IRequestHandler<CompleteProfileCommand, OneOf<UserDto, Error>>
    {
        private readonly ICaptainVehiclePhotoRepository _captainVehiclePhotoRepository;
        private readonly INotificationSettingRepository _notificationSettingRepository;
        private readonly ICaptainDocumentRepository _captainDocumentRepository;
        private readonly ICaptainVehicleRepository _captainVehicleRepository;
        private readonly IFileUploadRepository _fileUploadRepository;
        private readonly IPassengerRepository _passengerRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly DocumentHashOption _documentHashOption;
        private readonly ICaptainRepository _captainRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CompleteProfileCommandHandler(UserManager<ApplicationUser> userManager, IMapper mapper, IUnitOfWork unitOfWork,
            ICurrentUser currentUser, IPassengerRepository passengerRepository, IFileUploadRepository fileUploadRepository,
            ICaptainRepository captainRepository, ICaptainVehicleRepository captainVehicleRepository, IOptions<DocumentHashOption> documentHashOption,
            ICaptainVehiclePhotoRepository captainVehiclePhotoRepository, ICaptainDocumentRepository captainDocumentRepository,
            INotificationSettingRepository notificationSettingRepository)
        {
            _captainVehiclePhotoRepository = captainVehiclePhotoRepository;
            _notificationSettingRepository = notificationSettingRepository;
            _captainDocumentRepository = captainDocumentRepository;
            _captainVehicleRepository = captainVehicleRepository;
            _documentHashOption = documentHashOption.Value;
            _fileUploadRepository = fileUploadRepository;
            _passengerRepository = passengerRepository;
            _captainRepository = captainRepository;
            _userManager = userManager;
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<OneOf<UserDto, Error>> Handle(CompleteProfileCommand request, CancellationToken cancellationToken)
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
            else if (userRole == Role.CAPTAIN)
            {
                captain = await _captainRepository.GetCaptainByUserIdAsync(userId, cancellationToken);
                if (captain is null)
                    return CaptainErrors.CaptainNotFound;

                var fileIds = request.VehiclePhotos!
                    .Select(photo => photo.FileUploadId)
                    .Concat(request.VehicleDocuments!.SelectMany(document => document.Files.Select(file => file.FileUploadId)))
                    .ToList();
                if (fileIds.Distinct().Count() != fileIds.Count)
                    return FileErrors.InvalidAttachments;

                var uploadedFiles = await _fileUploadRepository.GetFilesByIdsAsync(fileIds, userId, cancellationToken);
                if (uploadedFiles.Count != fileIds.Count)
                    return FileErrors.InvalidAttachments;

                var newVehicle = _mapper.Map<CaptainVehicle>(request.Vehicle);
                newVehicle.CaptainId = captain.Id;

                var vehiclePhotos = _mapper.Map<List<CaptainVehiclePhoto>>(request.VehiclePhotos!);
                foreach (var photo in vehiclePhotos)
                {
                    photo.VehicleId = newVehicle.Id;
                }

                var vehicleDocuments = _mapper.Map<List<CaptainDocument>>(request.VehicleDocuments!);
                for (var i = 0; i < vehicleDocuments.Count; i++)
                {
                    var document = vehicleDocuments[i];
                    var documentNumber = request.VehicleDocuments![i].DocumentNumber?.Trim();
                    document.CaptainId = captain.Id;
                    document.VehicleId = newVehicle.Id;
                    if (!string.IsNullOrEmpty(documentNumber))
                    {
                        document.DocumentNumberEncrypted = DocumentNumberHelper.Hash(documentNumber, _documentHashOption.SecretKey);
                        document.DocumentNumberLast4 = DocumentNumberHelper.GetLast4(documentNumber);
                    }

                    foreach (var file in document.Files)
                    {
                        file.CaptainDocumentId = document.Id;
                    }
                }
                await _captainVehicleRepository.CreateCaptainVehicleAsync(newVehicle, cancellationToken);
                await _captainVehiclePhotoRepository.CreateCaptainVehiclePhotosAsync(vehiclePhotos, cancellationToken);
                await _captainDocumentRepository.CreateCaptainDocumentsAsync(vehicleDocuments, cancellationToken);
            }
            _mapper.Map(request, user);

            var newNotificationSetting = new NotificationSetting { UserId = userId };
            await _notificationSettingRepository.CreateNotificationSettingAsync(newNotificationSetting, cancellationToken);

            if (passenger is not null)
                passenger.HasOnboarded = true;
            else if (captain is not null)
                captain.HasOnboarded = true;

            await _unitOfWork.SaveAsync(cancellationToken);

            var result = _mapper.Map<UserDto>(user);
            result.Role = userRole;

            if (passenger is not null)
                _mapper.Map(passenger, result);
            else if (captain is not null)
                _mapper.Map(captain, result);
            return result;
        }
    }
}