using Microsoft.AspNetCore.Diagnostics;
using ShareRide.API.Contracts;
using ShareRide.API.Extensions;
using ShareRide.Domain.Errors;

namespace ShareRide.API.ExceptionHandling
{
    internal sealed class DomainExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not DomainException domainException)
                return false;

            var error = domainException.Error;

            httpContext.Response.StatusCode = error.Type.ToStatusCode();
            await httpContext.Response.WriteAsJsonAsync(new ErrorResponse(error.Code, error.Message), cancellationToken);

            return true;
        }
    }
}
