using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Authentication
{
    public sealed class JwtOptions
    {
        public const string SectionName = "Jwt";

        public string Issuer { get; init; } = default!;
        public string Audience { get; init; } = default!;
        public string SecretKey { get; init; } = default!;
        public int AccessTokenLifetimeMinutes { get; init; }
    }
}
