using ShareRide.Application.Abstractions.Persistence;
using ShareRide.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Persistence.Repositories
{
    internal sealed class RefreshTokenRepository(ShareRideDbContext dbContext) : IRefreshTokenRepository
    {
        public void Add(RefreshToken refreshToken) => dbContext.RefreshTokens.Add(refreshToken);
    }
}
