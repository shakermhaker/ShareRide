using Microsoft.AspNetCore.Mvc;
using ShareRide.API.Contracts.Auth;
using ShareRide.Application.Features.Auth.Register;
using ShareRide.API.Extensions;

namespace ShareRide.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController(RegisterUserHandler registerUserHandler) : ControllerBase
    {
        //CancellationToken otomatik .net dolduruyo
        [HttpPost("register")]
        //RegisterUserRequest kontrol ediyor uyuyşuyor mu diye
        public async Task<IActionResult> Register(RegisterUserRequest request, CancellationToken cancellationToken)
        {
            var command = new RegisterUserCommand(
                request.FirstName,
                request.LastName,
                request.Email,
                request.PhoneNumber,
                request.PreferredLanguage!.Value);

            var result = await registerUserHandler.Handle(command, cancellationToken);
            //NoContent 204 dönüyo başarılı ama veri dönmüyo
            return result.IsSuccess ? NoContent() : result.Error!.ToActionResult();
        }
    }
}
