using ShareRide.Domain.Common;
using ShareRide.Domain.Errors;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Domain.Entities
{
    public class VerificationCode : BaseEntity
    {
        public const int MaxAttempts = 5;
        public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);

        public Guid UserId { get; private set; }
        public User User { get; private set; } = default!;

        public string CodeHash { get; private set; } = default!;
        public DateTime ExpiresAt { get; private set; }
        public int AttemptCount { get; private set; }
        public DateTime? UsedAt { get; private set; }

        private VerificationCode() { }

        public VerificationCode(Guid userId, string codeHash, DateTime expiresAt)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(codeHash);

            if (expiresAt <= DateTime.UtcNow)
                throw new DomainException(DomainErrors.VerificationCode.ExpiryInPast);

            UserId = userId;
            CodeHash = codeHash;
            ExpiresAt = expiresAt;
        }

        public bool CanBeUsed() =>
            UsedAt is null
            && AttemptCount < MaxAttempts
            && DateTime.UtcNow < ExpiresAt;

        public void RegisterFailedAttempt()
        {
            if (!CanBeUsed())
                throw new DomainException(DomainErrors.VerificationCode.NotUsable);

            AttemptCount++;
        }

        public void MarkAsUsed()
        {
            if (!CanBeUsed())
                throw new DomainException(DomainErrors.VerificationCode.NotUsable);

            UsedAt = DateTime.UtcNow;
        }
    }
}
