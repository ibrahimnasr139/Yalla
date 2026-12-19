using Application.Contracts.Authentication;
using Application.Contracts.Repositories;
using Application.Features.Auth.Dtos;

namespace Application.Features.Auth.Commands.RefreshToken
{
    internal sealed class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, OneOf<AuthDto, Error>>
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly ITokenProvider _tokenProvider;
        private readonly IUnitOfWork _unitOfWork;

        public RefreshTokenCommandHandler(ITokenProvider tokenProvider, IUnitOfWork unitOfWork, IRefreshTokenRepository refreshTokenRepository)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _tokenProvider = tokenProvider;
            _unitOfWork = unitOfWork;
        }
        public async Task<OneOf<AuthDto, Error>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var refreshToken = await _refreshTokenRepository.GetRefreshTokenAsync(request.RefreshToken, cancellationToken);
            if (refreshToken is null || !refreshToken.IsActive)
                return UserErrors.Unauthorized;

            refreshToken.RevokedAt = DateTime.UtcNow;
            var accessToken = _tokenProvider.GenerateJwtToken(refreshToken.User, request.AccountType);
            (string newRefreshToken, DateTime expiresAt) = _tokenProvider.GenerateRefreshToken();
            await _refreshTokenRepository.CreateRefreshTokenAsync(new Domain.Entities.RefreshToken
            {
                Token = newRefreshToken,
                UserId = refreshToken.UserId,
                ExpiresAt = expiresAt
            }, cancellationToken);

            await _unitOfWork.SaveAsync(cancellationToken);
            return new AuthDto { AccessToken = accessToken, RefreshToken = newRefreshToken };
        }
    }
}