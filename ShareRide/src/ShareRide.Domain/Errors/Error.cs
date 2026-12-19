using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Domain.Errors
{
    public sealed record Error
    {
        private Error(string code, string message, ErrorType type)
        {
            Code = code;
            Message = message;
            Type = type;
        }

        public string Code { get; }
        public string Message { get; }
        public ErrorType Type { get; }

        public static Error Validation(string code, string message) => new(code, message, ErrorType.Validation);
        public static Error Conflict(string code, string message) => new(code, message, ErrorType.Conflict);
        public static Error Forbidden(string code, string message) => new(code, message, ErrorType.Forbidden);
        public static Error NotFound(string code, string message) => new(code, message, ErrorType.NotFound);
        public static Error Unauthorized(string code, string message) => new(code, message, ErrorType.Unauthorized);
    }
}
