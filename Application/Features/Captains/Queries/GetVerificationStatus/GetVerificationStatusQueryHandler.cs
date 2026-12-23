using Application.Contracts.Repositories;
using Application.Features.Captains.Dtos;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Captains.Queries.GetVerificationStatus
{
    internal sealed class GetVerificationStatusQueryHandler : IRequestHandler<GetVerificationStatusQuery, OneOf<CaptainVerificationDto, Error>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICaptainRepository _captainRepository;
        private readonly ICurrentUser _currentUser;

        public GetVerificationStatusQueryHandler(ICurrentUser currentUser, UserManager<ApplicationUser> userManager,
            ICaptainRepository captainRepository)
        {
            _captainRepository = captainRepository;
            _currentUser = currentUser;
            _userManager = userManager;
        }
        public async Task<OneOf<CaptainVerificationDto, Error>> Handle(GetVerificationStatusQuery request, CancellationToken cancellationToken)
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

            var requirements = captain.Vehicle is null
                ? []
                : DocumentRequirementsHelper.GetRequirements(captain.Vehicle.Type);

            var result = await _captainRepository.GetCaptainVerificationStatusAsync(userId, captain.Id, cancellationToken);
            result.RequiredDocuments = requirements
                .Select(requirement =>
                {
                    var document = result.RequiredDocuments.FirstOrDefault(d => d.Type == requirement.DocumentType);
                    var expiresAt = document?.ExpiresAt;
                    int? daysUntilExpiry = expiresAt is null ? null : expiresAt.Value.DayNumber - DateOnly.FromDateTime(DateTime.UtcNow).DayNumber;
                    var expiryState = !requirement.RequiresExpiryDate || expiresAt is null
                        ? DocumentExpiryState.NOT_APPLICABLE
                        : daysUntilExpiry < 0
                            ? DocumentExpiryState.EXPIRED
                            : daysUntilExpiry <= 30
                                ? DocumentExpiryState.EXPIRING_SOON
                                : DocumentExpiryState.VALID;
                    var status = document is null
                        ? VerificationStatus.MISSING
                        : document.Status != VerificationStatus.REJECTED && expiryState == DocumentExpiryState.EXPIRED
                            ? VerificationStatus.EXPIRED
                            : document.Status;
                    var replacement = document?.Replacement;
                    if (replacement?.Status == VerificationStatus.VERIFIED)
                        replacement = null;

                    return new RequiredDocumentDto
                    {
                        Type = requirement.DocumentType,
                        VehicleId = IsVehicleDocument(requirement.DocumentType) ? document?.VehicleId : null,
                        Status = status,
                        IsRequired = requirement.IsRequired,
                        RequiresExpiryDate = requirement.RequiresExpiryDate,
                        RequiresBackSide = requirement.RequiresBackSide,
                        ExpiresAt = expiresAt,
                        DaysUntilExpiry = daysUntilExpiry,
                        ExpiryState = expiryState,
                        RejectionReason = status == VerificationStatus.REJECTED ? document?.RejectionReason : null,
                        CanReplace = replacement is null && status is VerificationStatus.MISSING or VerificationStatus.REJECTED or VerificationStatus.EXPIRED or VerificationStatus.VERIFIED,
                        Replacement = replacement
                    };
                }).ToList();

            result.Vehicle ??= new VehicleVerificationDto { Status = VerificationStatus.MISSING };
            result.Vehicle.RejectionReason = result.Vehicle.Status == VerificationStatus.REJECTED
                ? result.Vehicle.RejectionReason
                : null;
            result.Vehicle.Photos = Enum.GetValues<VehiclePhotoType>()
                .Where(type => type is VehiclePhotoType.FRONT or VehiclePhotoType.SIDE or VehiclePhotoType.REAR)
                .Select(type =>
                {
                    var photo = result.Vehicle!.Photos.FirstOrDefault(existing => existing.Type == type);
                    return new VehiclePhotoVerificationDto
                    {
                        Type = type,
                        Status = photo?.Status ?? VerificationStatus.MISSING,
                        RejectionReason = photo?.Status == VerificationStatus.REJECTED ? photo.RejectionReason : null
                    };
                })
                .ToList();

            var rejectedDocument = result.RequiredDocuments.FirstOrDefault(document => document.IsRequired && document.Status == VerificationStatus.REJECTED);
            var rejectedPhoto = result.Vehicle.Photos.FirstOrDefault(photo => photo.Status == VerificationStatus.REJECTED);
            if (result.Status != VerificationStatus.SUSPENDED &&
                (rejectedDocument is not null || result.Vehicle.Status == VerificationStatus.REJECTED || rejectedPhoto is not null))
            {
                result.Status = VerificationStatus.REJECTED;
            }

            result.RejectionReason = result.Status == VerificationStatus.REJECTED
                ? result.RejectionReason ?? rejectedDocument?.RejectionReason ?? result.Vehicle.RejectionReason ?? rejectedPhoto?.RejectionReason
                : null;
            result.SuspensionReason = result.Status == VerificationStatus.SUSPENDED ? result.SuspensionReason : null;

            result.CanGoOnline = result.Status == VerificationStatus.VERIFIED &&
                result.RequiredDocuments.Where(document => document.IsRequired).All(document =>
                    document.Status == VerificationStatus.VERIFIED && document.ExpiryState != DocumentExpiryState.EXPIRED) &&
                result.Vehicle.Status == VerificationStatus.VERIFIED &&
                result.Vehicle.Photos.All(photo => photo.Status == VerificationStatus.VERIFIED);

            return result;
        }

        private static bool IsVehicleDocument(CaptainDocumentType documentType) =>
            documentType is CaptainDocumentType.VEHICLE_REGISTRATION or CaptainDocumentType.VEHICLE_INSURANCE;
    }
}
