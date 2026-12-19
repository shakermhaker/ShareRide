using Microsoft.AspNetCore.Mvc;
using ShareRide.API.Contracts;
using ShareRide.Domain.Errors;

namespace ShareRide.API.Extensions
{
    public static class ErrorExtensions
    {   
        //return ederken if şuysa buysa yerine .ToStatusCode() kullanmak için yazıldı
        public static int ToStatusCode(this ErrorType type) => type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            _ => StatusCodes.Status500InternalServerError
        };

        public static IActionResult ToActionResult(this Error error) =>
            new ObjectResult(new ErrorResponse(error.Code, error.Message))
            {
                StatusCode = error.Type.ToStatusCode()
            };
    }
}
