using System;
using System.Collections.Generic;
using System.Text;
using ShareRide.Domain.Entities;

namespace ShareRide.Application.Abstractions.Authentication
{
    public interface ITokenService
    {
        AccessToken CreateAccessToken(User user);
        string CreateRefreshToken();
        string HashRefreshToken(string refreshToken);
    }
}
