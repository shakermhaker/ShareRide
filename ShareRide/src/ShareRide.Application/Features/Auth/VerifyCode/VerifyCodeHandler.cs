using ShareRide.Application.Abstractions.Authentication;
using ShareRide.Application.Abstractions.Persistence;
using ShareRide.Application.Common.Errors;
using ShareRide.Application.Common.Results;
using ShareRide.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;


namespace ShareRide.Application.Features.Auth.VerifyCode
{
    public sealed class VerifyCodeHandler(
        IUserRepository users,
        IVerificationCodeRepository verificationCodes,
        IRefreshTokenRepository refreshTokens,
        IUnitOfWork unitOfWork,
        IVerificationCodeService codeService,
        ITokenService tokenService)
    {
        public async Task<Result<AuthTokens>> Handle(VerifyCodeCommand command, CancellationToken cancellationToken = default)
        {

            //artık giriş yaparken kodu girdi kod doğruysa jwt üretildi refresh db ye yazıldı
            var user = await users.GetByEmailAsync(User.NormalizeEmail(command.Email), cancellationToken);
            if (user is null)
                return ApplicationErrors.Auth.InvalidCode;

            var verificationCode = await verificationCodes.GetLatestByUserIdAsync(user.Id, cancellationToken);
            if (verificationCode is null || !verificationCode.CanBeUsed())
                return ApplicationErrors.Auth.InvalidCode;

            if (!codeService.VerifyCode(command.Code, verificationCode.CodeHash))
            {
                verificationCode.RegisterFailedAttempt();
                await unitOfWork.SaveChangesAsync(cancellationToken);
                return ApplicationErrors.Auth.InvalidCode;
            }

            verificationCode.MarkAsUsed();
            user.VerifyEmail();

            var accessToken = tokenService.CreateAccessToken(user);
            var refreshTokenValue = tokenService.CreateRefreshToken();
            var refreshToken = new RefreshToken(user.Id, tokenService.HashRefreshToken(refreshTokenValue), command.DeviceInfo);
            refreshTokens.Add(refreshToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return new AuthTokens(accessToken, refreshTokenValue, refreshToken.ExpiresAt);
        }
    }
}
