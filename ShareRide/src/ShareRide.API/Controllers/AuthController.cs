using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using ShareRide.API.Authentication;
using ShareRide.API.Contracts.Auth;
using ShareRide.API.Extensions;
using ShareRide.Application.Common.Errors;
using ShareRide.Application.Features.Auth.Logout;
using ShareRide.Application.Features.Auth.Refresh;
using ShareRide.Application.Features.Auth.Register;
using ShareRide.Application.Features.Auth.RequestCode;
using ShareRide.Application.Features.Auth.VerifyCode;
using System.Security.Claims;

namespace ShareRide.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController(
        RegisterUserHandler registerUserHandler,
        RequestCodeHandler requestCodeHandler,
        VerifyCodeHandler verifyCodeHandler,
        RefreshHandler refreshHandler,
        LogoutHandler logoutHandler) : ControllerBase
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
                request.PreferredLanguage!.Value,
                request.AcceptTerms!.Value);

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
            var userAgent = GetUserAgent();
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


        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(CancellationToken cancellationToken)
        {
            var refreshToken = Request.Cookies[AuthCookies.RefreshToken];
            if (string.IsNullOrEmpty(refreshToken))
                return ApplicationErrors.Auth.InvalidRefreshToken.ToActionResult();

            var result = await refreshHandler.Handle(new RefreshCommand(refreshToken, GetUserAgent()), cancellationToken);
            if (result.IsFailure)
            {
                AuthCookies.Delete(Response);
                return result.Error!.ToActionResult();
            }

            AuthCookies.Append(Response, result.Value);
            return NoContent();
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(CancellationToken cancellationToken)
        {
            await logoutHandler.Handle(new LogoutCommand(Request.Cookies[AuthCookies.RefreshToken]), cancellationToken);
            AuthCookies.Delete(Response);
            return NoContent();
        }













        private string? GetUserAgent()
        {
            var userAgent = Request.Headers.UserAgent.ToString();
            return string.IsNullOrWhiteSpace(userAgent) ? null : userAgent;
        }
    }
}
