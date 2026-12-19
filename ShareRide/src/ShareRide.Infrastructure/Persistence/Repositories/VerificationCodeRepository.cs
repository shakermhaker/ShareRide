using Microsoft.EntityFrameworkCore;
using ShareRide.Application.Abstractions.Persistence;
using ShareRide.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Persistence.Repositories
{
    internal sealed class VerificationCodeRepository(ShareRideDbContext dbContext) : IVerificationCodeRepository
    {
        public void Add(VerificationCode verificationCode) => dbContext.VerificationCodes.Add(verificationCode);
        public Task<VerificationCode?> GetLatestByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
            dbContext.VerificationCodes
                .Where(v => v.UserId == userId)
                .OrderByDescending(v => v.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);
    }
}
