using ShareRide.Application.Features.Auth;

namespace ShareRide.API.Authentication
{
    public static class AuthCookies
    {
        public const string AccessToken = "access_token";
        public const string RefreshToken = "refresh_token";
        private const string RefreshTokenPath = "/api/auth";

        public static void Append(HttpResponse response, AuthTokens tokens)
        {
            response.Cookies.Append(AccessToken, tokens.AccessToken.Token,
                Options("/", tokens.AccessToken.ExpiresAt));

            response.Cookies.Append(RefreshToken, tokens.RefreshToken,
                Options(RefreshTokenPath, tokens.RefreshTokenExpiresAt));
        }

        public static void Delete(HttpResponse response)
        {
            response.Cookies.Delete(AccessToken, Options("/", null));
            response.Cookies.Delete(RefreshToken, Options(RefreshTokenPath, null));
        }

        private static CookieOptions Options(string path, DateTime? expires) => new()
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = path,
            Expires = expires
        };
    }
}
