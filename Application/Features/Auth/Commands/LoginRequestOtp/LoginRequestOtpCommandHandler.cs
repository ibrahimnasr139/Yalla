using Application.Contracts.Abstractions;
using Application.Contracts.ExternalServices.Sms;
using Application.Features.Auth.Dtos;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Auth.Commands.LoginRequestOtp
{
    internal class LoginRequestOtpCommandHandler : IRequestHandler<LoginRequestOtpCommand, OneOf<RequestOtpDto, Error>>
    {
        private readonly IOtpRateLimitService _otpRateLimitService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly HybridCache _hybridCache;
        private readonly ISmsService _smsService;
        public LoginRequestOtpCommandHandler(HybridCache hybridCache, ISmsService smsService,
            UserManager<ApplicationUser> userManager, IOtpRateLimitService otpRateLimitService)
        {
            _otpRateLimitService = otpRateLimitService;
            _userManager = userManager;
            _hybridCache = hybridCache;
            _smsService = smsService;
        }
        public async Task<OneOf<RequestOtpDto, Error>> Handle(LoginRequestOtpCommand request, CancellationToken cancellationToken)
        {
            if (request.AccountType is not (Role.CAPTAIN or Role.PASSENGER))
                return OtpErrors.InvalidAccountType;

            var phone = PhoneNumberHelper.NormalizeEgyptMobile(request.PhoneNumber);
            if (phone is null)
                return OtpErrors.InvalidPhoneNumber;

            var user = await _userManager.FindByNameAsync(phone);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!await _userManager.IsInRoleAsync(user, request.AccountType.ToString()))
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            if (!user.PhoneNumberConfirmed)
                return UserErrors.PhoneNumberNotConfirmed;

            var limit = await _otpRateLimitService.TryConsumeAsync(phone);
            if (limit != OtpRateLimitResult.Allowed)
            {
                return limit switch
                {
                    OtpRateLimitResult.CooldownActive => OtpErrors.CooldownActive,
                    OtpRateLimitResult.DailyLimitExceeded => OtpErrors.DailyLimitExceeded,
                    _ => OtpErrors.ServiceBusy
                };
            }

            var otpCode = await GenerateOtpHelper.GenerateOtp(phone, request.AccountType, _hybridCache, cancellationToken);
            var smsResult = await _smsService.SendAsync(phone, SmsMessagesConstants.SignUpOtp(otpCode), cancellationToken: cancellationToken);
            if (!smsResult.IsSuccess)
            {
                var cacheKey = $"otp:code:{request.AccountType}:{phone}";
                await _hybridCache.RemoveAsync(cacheKey, cancellationToken);
                return OtpErrors.SmsProviderFailed;
            }
            return new RequestOtpDto { ExpiresAt = DateTime.UtcNow.AddMinutes(10) };
        }
    }
}