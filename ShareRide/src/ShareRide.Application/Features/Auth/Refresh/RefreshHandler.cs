using ShareRide.Application.Abstractions.Authentication;
using ShareRide.Application.Abstractions.Persistence;
using ShareRide.Application.Common.Errors;
using ShareRide.Application.Common.Results;
using ShareRide.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Application.Features.Auth.Refresh
{
    public sealed class RefreshHandler(
        IRefreshTokenRepository refreshTokens,
        IUnitOfWork unitOfWork,
        ITokenService tokenService)
    {
        public async Task<Result<AuthTokens>> Handle(RefreshCommand command, CancellationToken cancellationToken = default)
        {
            var current = await refreshTokens.GetByTokenHashAsync(
                tokenService.HashRefreshToken(command.RefreshToken), cancellationToken);

            if (current is null || !current.IsActive())
                return ApplicationErrors.Auth.InvalidRefreshToken;

            // Rotation: eskisini iptal et, aynı cihaz için yenisini ver.
            current.Revoke();

            var accessToken = tokenService.CreateAccessToken(current.User);
            var newTokenValue = tokenService.CreateRefreshToken();
            var newToken = new RefreshToken(current.UserId, tokenService.HashRefreshToken(newTokenValue), command.DeviceInfo);
            refreshTokens.Add(newToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return new AuthTokens(accessToken, newTokenValue, newToken.ExpiresAt);
        }
    }
}
