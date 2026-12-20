using System;
using System.Collections.Generic;
using System.Text;
using ShareRide.Domain.Errors;

namespace ShareRide.Application.Common.Errors
{
    public static class ApplicationErrors
    {
        public static class User
        {
            public static readonly Error EmailAlreadyExists =
                Error.Conflict("User.EmailAlreadyExists", "This email is already registered.");

            public static readonly Error PhoneNumberAlreadyExists =
                Error.Conflict("User.PhoneNumberAlreadyExists", "This phone number is already registered.");

            public static readonly Error TermsNotAccepted =
                Error.Validation("User.TermsNotAccepted", "The Terms of Use must be accepted to create an account.");
        }
        public static class Auth
        {
            public static readonly Error InvalidCode =
                Error.Validation("Auth.InvalidCode", "The code is invalid or has expired.");
            public static readonly Error InvalidRefreshToken =
                Error.Unauthorized("Auth.InvalidRefreshToken", "The session has expired. Please sign in again.");
        }
    }
}
