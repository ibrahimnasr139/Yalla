using Application.Contracts.Authentication;
using Application.Contracts.Repositories;
using Application.Features.Auth.Dtos;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;
using System.Net;

namespace Application.Features.Auth.Commands.SignUpVerifyOtp
{
    internal sealed class SignUpVerifyOtpCommandHandler : IRequestHandler<SignUpVerifyOtpCommand, OneOf<VerifyOtpDto, Error>>
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IPassengerRepository _passengerRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICaptainRepository _captainRepository;
        private readonly ITokenProvider _tokenProvider;
        private readonly HybridCache _hybridCache;
        private readonly IUnitOfWork _unitOfWork;
        public SignUpVerifyOtpCommandHandler(ITokenProvider tokenProvider, HybridCache hybridCache, IUnitOfWork unitOfWork,
            IRefreshTokenRepository refreshTokenRepository, IPassengerRepository passengerRepository, ICaptainRepository captainRepository,
            UserManager<ApplicationUser> userManager)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _passengerRepository = passengerRepository;
            _captainRepository = captainRepository;
            _tokenProvider = tokenProvider;
            _userManager = userManager;
            _hybridCache = hybridCache;
            _unitOfWork = unitOfWork;
        }
        public async Task<OneOf<VerifyOtpDto, Error>> Handle(SignUpVerifyOtpCommand request, CancellationToken cancellationToken)
        {
            if (request.AccountType is not (Role.CAPTAIN or Role.PASSENGER))
                return OtpErrors.InvalidAccountType;

            var phone = PhoneNumberHelper.NormalizeEgyptMobile(request.PhoneNumber);
            if (phone is null)
                return OtpErrors.InvalidPhoneNumber;

            var cacheKey = $"otp:code:{request.AccountType}:{phone}";
            var cachedOtp = await _hybridCache.GetOrCreateAsync
            (
                cacheKey,
                _ => ValueTask.FromResult<string?>(null),
                cancellationToken: cancellationToken
            );
            if (string.IsNullOrEmpty(cachedOtp) || !string.Equals(request.Code, cachedOtp, StringComparison.Ordinal))
                return OtpErrors.InvalidOtpCode;

            var user = await _userManager.FindByNameAsync(phone);
            var isNewUser = user is null;
            if (user is not null)
            {
                var profileExists = request.AccountType switch
                {
                    Role.CAPTAIN => await _captainRepository.ExistsByUserIdAsync(user.Id, cancellationToken),
                    Role.PASSENGER => await _passengerRepository.ExistsByUserIdAsync(user.Id, cancellationToken),
                    _ => false
                };
                if (profileExists)
                    return UserErrors.PhoneAlreadyRegistered;
            }
            user ??= new ApplicationUser
            {
                UserName = phone,
                PhoneNumber = phone,
                PhoneNumberConfirmed = true,
                IsActive = true
            };

            Captain? newCaptain = null;
            Passenger? newPassenger = null;

            if (request.AccountType is Role.CAPTAIN)
                newCaptain = new Captain { UserId = user.Id };
            else
                newPassenger = new Passenger { UserId = user.Id };

            string refreshTokenValue;
            DateTime refreshTokenExpiresAt;
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                if (isNewUser)
                {
                    var createUserResult = await _userManager.CreateAsync(user);
                    if (!createUserResult.Succeeded)
                    {
                        await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                        return new Error("UserCreationFailed", createUserResult.Errors.First().Description, HttpStatusCode.BadRequest);
                    }
                }
                if (!await _userManager.IsInRoleAsync(user, request.AccountType.ToString()))
                {
                    var roleResult = await _userManager.AddToRoleAsync(user, request.AccountType.ToString());
                    if (!roleResult.Succeeded)
                    {
                        await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                        return new Error("RoleAssignmentFailed", roleResult.Errors.First().Description, HttpStatusCode.InternalServerError);
                    }
                }

                if (newCaptain is not null)
                    await _captainRepository.CreateCaptainAsync(newCaptain, cancellationToken);

                if (newPassenger is not null)
                    await _passengerRepository.CreatePassengerAsync(newPassenger, cancellationToken);

                (refreshTokenValue, refreshTokenExpiresAt) = _tokenProvider.GenerateRefreshToken();
                var refreshToken = new Domain.Entities.RefreshToken
                {
                    Token = refreshTokenValue,
                    ExpiresAt = refreshTokenExpiresAt,
                    UserId = user.Id
                };
                await _refreshTokenRepository.CreateRefreshTokenAsync(refreshToken, cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }

            var accessToken = _tokenProvider.GenerateJwtToken(user, request.AccountType);
            await _hybridCache.RemoveAsync(cacheKey, cancellationToken);

            return new VerifyOtpDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshTokenValue,
<<<<<<< HEAD
                RequiresProfileCompletion = user.FirstName is not null,
=======
                RequiresProfileCompletion = user.FirstName is null,
>>>>>>> master
                User = new UserDto
                {
                    Id = newPassenger?.Id ?? newCaptain?.Id ?? Guid.Empty,
                    PhoneNumber = phone,
                    FullName = $"{user.FirstName} {user.LastName}",
                    Email = user.Email,
                    AvatarUrl = user.ProfilePicture,
                    DateOfBirth = user.BirthDate,
                    Gender = user.Gender,
                    Role = request.AccountType
                }
            };
        }
    }
}