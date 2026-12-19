using ShareRide.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Application.Abstractions.Persistence
{
    public interface IRefreshTokenRepository
    {
        void Add(RefreshToken refreshToken);
        Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    }
}
