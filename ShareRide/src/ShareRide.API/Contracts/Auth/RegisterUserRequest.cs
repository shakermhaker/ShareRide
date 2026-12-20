using ShareRide.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ShareRide.API.Contracts.Auth
{

    //controller için doğrulama modeli
    public sealed record RegisterUserRequest(
        [Required, MaxLength(100)] string FirstName,
        [Required, MaxLength(100)] string LastName,
        [Required, EmailAddress, MaxLength(254)] string Email,
        [Required, Phone, MaxLength(20)] string PhoneNumber,
        [Required] Language? PreferredLanguage,
        [Required] bool? AcceptTerms);
}
