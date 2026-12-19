using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Application.Features.Auth.Logout
{
    public sealed record LogoutCommand(string? RefreshToken);
}
