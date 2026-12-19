using System.ComponentModel.DataAnnotations;

namespace ShareRide.API.Contracts.Auth
{
    public sealed record VerifyCodeRequest(
        [Required, EmailAddress, MaxLength(254)] string Email,
        [Required, RegularExpression(@"^\d{6}$")] string Code);
}
