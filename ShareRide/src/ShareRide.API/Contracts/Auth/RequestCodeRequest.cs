using System.ComponentModel.DataAnnotations;

namespace ShareRide.API.Contracts.Auth
{
    public sealed record RequestCodeRequest(
        [Required, EmailAddress, MaxLength(254)] string Email);
}
