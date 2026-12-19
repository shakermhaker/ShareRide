using ShareRide.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Domain.Entities
{
    public class RefreshToken : BaseEntity
    {
        public const int DeviceInfoMaxLength = 512;
        public static readonly TimeSpan Lifetime = TimeSpan.FromDays(30);

        public Guid UserId { get; private set; }
        public User User { get; private set; } = default!;

        public string TokenHash { get; private set; } = default!;
        public DateTime ExpiresAt { get; private set; }
        public DateTime? RevokedAt { get; private set; }
        //DeviceInfoyu giriş yaparken kullanıcının hangi cihazından giriş yapıldı onun bilgisini tutmak için var 
        //refresh tokenlar karışmasın diye vs vs yani gidip iphneden girdi diye pcde ki 30 günlük refresh tokenı geçersiz olmasın diye tşk bb.
        public string? DeviceInfo { get; private set; }

        private RefreshToken() { }

        public RefreshToken(Guid userId, string tokenHash, string? deviceInfo)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);

            UserId = userId;
            TokenHash = tokenHash;
            ExpiresAt = DateTime.UtcNow.Add(Lifetime);
            DeviceInfo = deviceInfo is { Length: > DeviceInfoMaxLength }
                ? deviceInfo[..DeviceInfoMaxLength]
                : deviceInfo;
        }

        public bool IsActive() => RevokedAt is null && DateTime.UtcNow < ExpiresAt;

        public void Revoke()
        {
            if (RevokedAt is not null)
                return;

            RevokedAt = DateTime.UtcNow;
        }
    }
}
