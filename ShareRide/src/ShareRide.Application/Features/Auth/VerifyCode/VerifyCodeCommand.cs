using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Application.Features.Auth.VerifyCode
{
    public sealed record VerifyCodeCommand(string Email, string Code, string? DeviceInfo);
}
