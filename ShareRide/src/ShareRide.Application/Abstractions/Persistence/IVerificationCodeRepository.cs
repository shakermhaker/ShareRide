using System;
using System.Collections.Generic;
using System.Text;
using ShareRide.Domain.Entities;

namespace ShareRide.Application.Abstractions.Persistence
{
    public interface IVerificationCodeRepository
    {
        void Add(VerificationCode verificationCode);
        Task<VerificationCode?> GetLatestByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
