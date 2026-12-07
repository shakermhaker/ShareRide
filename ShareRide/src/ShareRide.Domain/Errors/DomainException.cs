using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Domain.Errors
{
    public sealed class DomainException : Exception
    {
        public Error Error { get; }

        public DomainException(Error error) : base(error.Message)
        {
            Error = error;
        }
    }
}
