using Application.Contracts.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Files.Commands.VideoStatus
{
    internal sealed class VideoStatusCommandHandler : IRequestHandler<VideoStatusCommand, OneOf<Unit,Error>>
    {
        private readonly IFileUploadRepository _fileUploadRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUser _currentUser;
        public VideoStatusCommandHandler(IFileUploadRepository fileUploadRepository, IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager, ICurrentUser currentUser)
        {
            _fileUploadRepository = fileUploadRepository;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _currentUser = currentUser;
        }
        public async Task<OneOf<Unit, Error>> Handle(VideoStatusCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            var file = await _fileUploadRepository.GetFileByIdAsync(request.Id, cancellationToken);
            if (file is null)
                return FileErrors.FileNotFound;

            if (request.Status is not FileStatus.PENDING)
                file.Status = request.Status;
            else
                return FileErrors.InvalidAttachments;

            await _unitOfWork.SaveAsync(cancellationToken);
            return Unit.Value;
        }
    }
}