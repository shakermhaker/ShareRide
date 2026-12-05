using ShareRide.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Domain.Entities
{
    public class VerificationCode : BaseEntity
    {
        public const int MaxAttempts = 5;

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
                throw new ArgumentException("Kodun bitiş zamanı gelecekte olmalı.");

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
                throw new InvalidOperationException("Bu kod artık kullanılamaz.");

            AttemptCount++;
        }

        public void MarkAsUsed()
        {
            if (!CanBeUsed())
                throw new InvalidOperationException("Bu kod artık kullanılamaz.");

            UsedAt = DateTime.UtcNow;
        }
    }
}
