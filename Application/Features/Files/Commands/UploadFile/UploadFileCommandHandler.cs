using Application.Contracts.ExternalServices.Files;
using Application.Contracts.Repositories;
using Application.Features.Files.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Files.Commands.UploadFile
{
    internal class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, OneOf<UploadFileDto, Error>>
    {
        private readonly IFileService _fileService;
        private readonly IFileUploadRepository _fileUploadRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public UploadFileCommandHandler(IFileService fileService, IFileUploadRepository fileUploadRepository, ICurrentUser currentUser,
            IHttpContextAccessor httpContextAccessor, IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _fileService = fileService;
            _fileUploadRepository = fileUploadRepository;
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }
        public async Task<OneOf<UploadFileDto, Error>> Handle(UploadFileCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            var fileType = _fileService.GetFileType(request.File.ContentType);
            var fileId = Guid.CreateVersion7();
            var fileName = request.Name ?? request.File.FileName;
            var path = _fileService.GetPath(fileId.ToString(), fileName, request.Folder, request.File.FileName);

            var cdnUrl = await _fileService.UploadFileAsync(request.File, path);
            if (cdnUrl == null)
                return FileErrors.UploadFailed;

            var newFile = new FileUpload
            {
                Id = fileId,
                Name = fileName,
                Size = request.File.Length,
                Type = fileType,
                Status = FileStatus.UPLOADED,
                Url = cdnUrl,
                UploadedBy = userId
            };
            await _fileUploadRepository.CreateFileAsync(newFile, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);
            return new UploadFileDto
            {
                FileId = fileId.ToString(),
                FileType = fileType.ToString(),
                Url = cdnUrl,
                OriginalName = fileName,
                Size = request.File.Length
            };
        }
    }
}