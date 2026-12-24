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

            var result = await _captainRepository.GetCaptainVerificationStatusAsync(userId, captain.Id, cancellationToken);

            BuildRequiredDocuments(result, captain, DateOnly.FromDateTime(DateTime.UtcNow));
            NormalizeVehicle(result);
            NormalizeVerificationStatus(result);
            result.CanGoOnline = CanCaptainGoOnline(result);
            return result;
        }
        private static void BuildRequiredDocuments(CaptainVerificationDto result, Captain captain, DateOnly today)
        {
            var requirements = captain.Vehicle is null
                ? []
                : DocumentRequirementsHelper.GetRequirements(captain.Vehicle.Type);

            result.RequiredDocuments = requirements
                .Select(requirement =>
                {
                    var document = result.RequiredDocuments.FirstOrDefault(d => d.Type == requirement.DocumentType);

                    var (daysUntilExpiry, expiryState) = GetExpiryInfo(document?.ExpiresAt, requirement.RequiresExpiryDate, today);

                    var status = GetDocumentStatus(document, expiryState);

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
                        ExpiresAt = document?.ExpiresAt,
                        DaysUntilExpiry = daysUntilExpiry,
                        ExpiryState = expiryState,
                        RejectionReason = status == VerificationStatus.REJECTED
                            ? document?.RejectionReason
                            : null,
                        CanReplace = replacement is null &&
                            status is VerificationStatus.MISSING
                                or VerificationStatus.REJECTED
                                or VerificationStatus.EXPIRED
                                or VerificationStatus.VERIFIED,
                        Replacement = replacement
                    };
                })
                .ToList();
        }
        private static (int? Days, DocumentExpiryState State) GetExpiryInfo(DateOnly? expiresAt, bool requiresExpiryDate, DateOnly today)
        {
            if (!requiresExpiryDate || expiresAt is null)
                return (null, DocumentExpiryState.NOT_APPLICABLE);

            var days = expiresAt.Value.DayNumber - today.DayNumber;

            var state = days switch
            {
                < 0 => DocumentExpiryState.EXPIRED,
                <= 30 => DocumentExpiryState.EXPIRING_SOON,
                _ => DocumentExpiryState.VALID
            };

            return (days, state);
        }
        private static VerificationStatus GetDocumentStatus(RequiredDocumentDto? document, DocumentExpiryState expiryState)
        {
            if (document is null)
                return VerificationStatus.MISSING;

            if (document.Status is VerificationStatus.PENDING or VerificationStatus.UNDER_REVIEW
                or VerificationStatus.REJECTED or VerificationStatus.SUSPENDED)
                return document.Status;

            if (expiryState == DocumentExpiryState.EXPIRED)
                return VerificationStatus.EXPIRED;

            return document.Status;
        }
        private static void NormalizeVehicle(CaptainVerificationDto result)
        {
            result.Vehicle ??= new VehicleVerificationDto
            {
                Status = VerificationStatus.MISSING
            };

            result.Vehicle.RejectionReason =
                result.Vehicle.Status == VerificationStatus.REJECTED ? result.Vehicle.RejectionReason : null;

            NormalizeVehiclePhotos(result.Vehicle);
        }
        private static void NormalizeVehiclePhotos(VehicleVerificationDto vehicle)
        {
            var photoTypes = new[]
            {
                VehiclePhotoType.FRONT,
                VehiclePhotoType.SIDE,
                VehiclePhotoType.REAR
            };

            vehicle.Photos = photoTypes
                .Select(type =>
                {
                    var photo = vehicle.Photos
                        .FirstOrDefault(p => p.Type == type);

                    return new VehiclePhotoVerificationDto
                    {
                        Type = type,
                        Status = photo?.Status ?? VerificationStatus.MISSING,

                        RejectionReason =
                            photo?.Status == VerificationStatus.REJECTED
                                ? photo.RejectionReason
                                : null
                    };
                })
                .ToList();
        }
        private static void NormalizeVerificationStatus(CaptainVerificationDto result)
        {
            result.SuspensionReason =
                result.Status == VerificationStatus.SUSPENDED
                    ? result.SuspensionReason
                    : null;

            if (result.Status == VerificationStatus.SUSPENDED)
                return;

            var rejectedDocument = result.RequiredDocuments
                .FirstOrDefault(d =>
                    d.IsRequired &&
                    d.Status == VerificationStatus.REJECTED);

            var rejectedPhoto = result.Vehicle!.Photos
                .FirstOrDefault(p =>
                    p.Status == VerificationStatus.REJECTED);

            var isRejected =
                rejectedDocument is not null ||
                result.Vehicle.Status == VerificationStatus.REJECTED ||
                rejectedPhoto is not null;

            if (isRejected)
                result.Status = VerificationStatus.REJECTED;

            result.RejectionReason =
                result.Status == VerificationStatus.REJECTED
                    ? result.RejectionReason ??
                      rejectedDocument?.RejectionReason ??
                      result.Vehicle.RejectionReason ??
                      rejectedPhoto?.RejectionReason
                    : null;
        }
        private static bool CanCaptainGoOnline(CaptainVerificationDto result)
        {
            return result.Status == VerificationStatus.VERIFIED
                && result.RequiredDocuments
                    .Where(d => d.IsRequired)
                    .All(d => d.Status == VerificationStatus.VERIFIED && d.ExpiryState != DocumentExpiryState.EXPIRED)
                && result.Vehicle!.Status == VerificationStatus.VERIFIED
                && result.Vehicle.Photos.All(p => p.Status == VerificationStatus.VERIFIED);
        }
        private static bool IsVehicleDocument(CaptainDocumentType documentType) =>
            documentType is CaptainDocumentType.VEHICLE_REGISTRATION or CaptainDocumentType.VEHICLE_INSURANCE;
    }
}