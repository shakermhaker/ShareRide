using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Application.Abstractions.Authentication
{
    public sealed record AccessToken(string Token, DateTime ExpiresAt);
}
