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
        }
    }
}
