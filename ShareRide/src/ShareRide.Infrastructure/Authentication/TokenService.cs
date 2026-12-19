using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using ShareRide.Application.Abstractions.Authentication;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using ShareRide.Domain.Entities;


namespace ShareRide.Infrastructure.Authentication
{
    internal sealed class TokenService(JwtOptions options) : ITokenService
    {
        private readonly SigningCredentials _signingCredentials = new(
            new SymmetricSecurityKey(Convert.FromBase64String(options.SecretKey)),
            SecurityAlgorithms.HmacSha256);

        public AccessToken CreateAccessToken(User user)
        {
            var expiresAt = DateTime.UtcNow.AddMinutes(options.AccessTokenLifetimeMinutes);

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = options.Issuer,
                Audience = options.Audience,
                Expires = expiresAt,
                SigningCredentials = _signingCredentials,
                Claims = new Dictionary<string, object>
                {
                    [JwtRegisteredClaimNames.Sub] = user.Id.ToString()
                }
            };

            return new AccessToken(new JsonWebTokenHandler().CreateToken(descriptor), expiresAt);
        }

        public string CreateRefreshToken() =>
            Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

        public string HashRefreshToken(string refreshToken) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
    }
}
