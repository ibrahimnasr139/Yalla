using Application.Contracts.ExternalServices.Files;
using Application.Contracts.ExternalServices.Files.Dtos;
using Application.Contracts.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Files.Commands.CreateUpload
{
    internal class CreateUploadCommandHandler : IRequestHandler<CreateUploadCommand, OneOf<CreateUploadDto, Error>>
    {
        private readonly IFileService _fileService;
        private readonly IFileUploadRepository _fileUploadRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        public CreateUploadCommandHandler(IFileService fileService, IUnitOfWork unitOfWork, ICurrentUser currentUser,
            IFileUploadRepository fileRepository, UserManager<ApplicationUser> userManager)
        {
            _fileService = fileService;
            _fileUploadRepository = fileRepository;
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }
        public async Task<OneOf<CreateUploadDto, Error>> Handle(CreateUploadCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            var credentials = await _fileService.CreateUploadCredentialsAsync(request.Title, request.Size, cancellationToken);
            if (credentials is null)
                return FileErrors.UploadFailed;

            if (!Guid.TryParse(credentials.VideoId, out var fileId))
                return FileErrors.UploadFailed;

            var newFile = new FileUpload
            {
                Id = fileId,
                Name = request.Title,
                Size = request.Size,
                Type = FileType.VIDEO,
                Status = FileStatus.PENDING,
                Url = credentials.HlsUrl,
                UploadedBy = userId
            };
            await _fileUploadRepository.CreateFileAsync(newFile, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);
            return credentials;
        }
    }
}