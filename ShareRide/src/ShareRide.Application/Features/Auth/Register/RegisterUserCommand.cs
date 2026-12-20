using ShareRide.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Application.Features.Auth.Register
{
    public sealed record RegisterUserCommand(
        string FirstName,
        string LastName,
        string Email,
        string PhoneNumber,
        Language PreferredLanguage,
        bool AcceptTerms);
}
