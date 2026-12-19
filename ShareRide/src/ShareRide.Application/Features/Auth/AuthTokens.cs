using ShareRide.Application.Abstractions.Authentication;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Application.Features.Auth
{
    public sealed record AuthTokens(AccessToken AccessToken, string RefreshToken, DateTime RefreshTokenExpiresAt);
}
