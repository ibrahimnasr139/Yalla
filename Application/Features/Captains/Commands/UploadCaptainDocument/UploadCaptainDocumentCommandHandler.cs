using Application.Common.Options;
using Application.Contracts.Repositories;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Application.Features.Captains.Commands.UploadCaptainDocument
{
    internal sealed class UploadCaptainDocumentCommandHandler : IRequestHandler<UploadCaptainDocumentCommand, OneOf<string, Error>>
    {
        private readonly ICaptainDocumentRepository _captainDocumentRepository;
        private readonly IFileUploadRepository _fileUploadRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICaptainRepository _captainRepository;
        private readonly DocumentHashOption _options;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UploadCaptainDocumentCommandHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            ICaptainRepository captainRepository, IFileUploadRepository fileUploadRepository, IUnitOfWork unitOfWork,
            ICaptainDocumentRepository captainDocumentRepository, IOptions<DocumentHashOption> options, IMapper mapper)
        {
            _captainDocumentRepository = captainDocumentRepository;
            _fileUploadRepository = fileUploadRepository;
            _captainRepository = captainRepository;
            _currentUser = currentUser;
            _userManager = userManager;
            _options = options.Value;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<OneOf<string, Error>> Handle(UploadCaptainDocumentCommand request, CancellationToken cancellationToken)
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

            var fileIds = request.Files.Select(file => file.FileId).ToList();
            if (fileIds.Distinct().Count() != fileIds.Count)
                return FileErrors.InvalidAttachments;

            var uploadedFiles = await _fileUploadRepository.GetFilesByIdsAsync(fileIds, userId, cancellationToken);
            if (uploadedFiles.Count != fileIds.Count)
                return FileErrors.InvalidAttachments;

            var previousDocuments = await _captainDocumentRepository.GetCaptainDocumentsByTypeAsync(captain.Id, request.DocumentType, cancellationToken);

            var hasOpenReplacement = previousDocuments
                .Any(d => d.SupersededAt is null &&
                    (d.VerificationStatus == VerificationStatus.PENDING || d.VerificationStatus == VerificationStatus.UNDER_REVIEW));
            if (hasOpenReplacement)
                return CaptainDocumentErrors.ReplacementAlreadyOpen;

            var currentDocument = previousDocuments
                .Where(d => (d.VerificationStatus == VerificationStatus.VERIFIED ||
                    d.VerificationStatus == VerificationStatus.REJECTED) && d.SupersededAt is null)
                .OrderByDescending(d => d.SubmittedAt)
                .FirstOrDefault();

            var newCaptainDocument = _mapper.Map<CaptainDocument>(request);
            newCaptainDocument.CaptainId = captain.Id;
            newCaptainDocument.VehicleId = captain.Vehicle.Id;
            newCaptainDocument.ReplacesDocumentId = currentDocument?.Id;
            newCaptainDocument.SupersededAt = currentDocument is not null ? DateTime.UtcNow : null;
            newCaptainDocument.DocumentNumberEncrypted = request.DocumentNumber is not null ? DocumentNumberHelper.Hash(request.DocumentNumber, _options.SecretKey) : null;
            newCaptainDocument.DocumentNumberLast4 = request.DocumentNumber is not null ? DocumentNumberHelper.GetLast4(request.DocumentNumber) : null;

            await _captainDocumentRepository.CreateCaptainDocumentAsync(newCaptainDocument, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);
            return ResponseConstants.CaptainDocumentUploaded;
        }
    }
}