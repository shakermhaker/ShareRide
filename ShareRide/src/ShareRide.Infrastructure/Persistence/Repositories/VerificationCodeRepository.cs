using ShareRide.Application.Abstractions.Persistence;
using System;
using System.Collections.Generic;
using System.Text;
using ShareRide.Domain.Entities;

namespace ShareRide.Infrastructure.Persistence.Repositories
{
    internal sealed class VerificationCodeRepository(ShareRideDbContext dbContext) : IVerificationCodeRepository
    {
        public void Add(VerificationCode verificationCode) => dbContext.VerificationCodes.Add(verificationCode);
    }
}
