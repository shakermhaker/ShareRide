using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Application.Features.Auth.RequestCode
{
    public sealed record RequestCodeCommand(string Email);
}
