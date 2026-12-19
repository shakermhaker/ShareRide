using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Application.Features.Auth.Refresh
{
    public sealed record RefreshCommand(string RefreshToken, string? DeviceInfo);
}
