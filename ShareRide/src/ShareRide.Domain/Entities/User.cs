using ShareRide.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;
using ShareRide.Domain.Enums;

namespace ShareRide.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FirstName { get; private set; } = default!;
        public string LastName { get; private set; } = default!;
        public string Email { get; private set; } = default!;

        public string PhoneNumber { get; private set; } = default!;
        public bool IsEmailVerified { get; private set; }
        public Language PreferredLanguage { get; private set; }

        // EF Core veritabanından okurken bu constructor'ı kullanır.
        private User() { }

        public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant(); // e posta adresini normalize etmek için yazıldı email ile user aratırken de aynı
        // kurallar ile aratmamız gerekeceği için fonksiyon olarak yazdıldı.
        public static string NormalizePhoneNumber(string phoneNumber) => phoneNumber.Trim();

        public User(string firstName, string lastName, string email, string phoneNumber, Language preferredLanguage)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
            ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);

            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            Email = NormalizeEmail(email);
            PhoneNumber = NormalizePhoneNumber(phoneNumber);
            PreferredLanguage = preferredLanguage;
        }

        public void VerifyEmail()
        {
            IsEmailVerified = true;
        }

        public void ChangeLanguage(Language language)
        {
            PreferredLanguage = language;
        }
    }
}
