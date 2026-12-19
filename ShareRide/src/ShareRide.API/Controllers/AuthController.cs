using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShareRide.API.Authentication;
using ShareRide.API.Contracts.Auth;
using ShareRide.API.Extensions;
using ShareRide.Application.Features.Auth.Register;
using ShareRide.Application.Features.Auth.RequestCode;
using ShareRide.Application.Features.Auth.VerifyCode;
using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace ShareRide.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController(
        RegisterUserHandler registerUserHandler,
        RequestCodeHandler requestCodeHandler,
        VerifyCodeHandler verifyCodeHandler) : ControllerBase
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


        [HttpPost("request-code")]
        public async Task<IActionResult> RequestCode(RequestCodeRequest request, CancellationToken cancellationToken)
        {
            var result = await requestCodeHandler.Handle(new RequestCodeCommand(request.Email), cancellationToken);
            return result.IsSuccess ? NoContent() : result.Error!.ToActionResult();
        }

        [HttpPost("verify-code")]
        public async Task<IActionResult> VerifyCode(VerifyCodeRequest request, CancellationToken cancellationToken)
        {
            var userAgent = Request.Headers.UserAgent.ToString();
            var command = new VerifyCodeCommand(
                request.Email,
                request.Code,
                string.IsNullOrWhiteSpace(userAgent) ? null : userAgent);

            var result = await verifyCodeHandler.Handle(command, cancellationToken);
            if (result.IsFailure)
                return result.Error!.ToActionResult();

            AuthCookies.Append(Response, result.Value);
            return NoContent();
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me() =>
            Ok(new { userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub) });


    }
}
