using ShareRide.Application.Abstractions.Authentication;
using ShareRide.Application.Abstractions.Persistence;
using ShareRide.Application.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Application.Features.Auth.Logout
{
    public sealed class LogoutHandler(
        IRefreshTokenRepository refreshTokens,
        IUnitOfWork unitOfWork,
        ITokenService tokenService)
    {
        public async Task<Result> Handle(LogoutCommand command, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(command.RefreshToken))
                return Result.Success();

            var token = await refreshTokens.GetByTokenHashAsync(
                tokenService.HashRefreshToken(command.RefreshToken), cancellationToken);

            if (token is not null)
            {
                token.Revoke();
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }

            return Result.Success();
        }
    }

}
