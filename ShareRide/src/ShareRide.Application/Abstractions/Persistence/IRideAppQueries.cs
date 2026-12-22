using ShareRide.Application.Features.RideApps;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Application.Abstractions.Persistence
{
    public interface IRideAppQueries
    {
        Task<IReadOnlyList<RideAppDto>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
