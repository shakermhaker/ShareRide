using ShareRide.Application.Abstractions.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Application.Features.RideApps
{
    public sealed class GetRideAppsHandler(IRideAppQueries rideApps)
    {
        public Task<IReadOnlyList<RideAppDto>> Handle(CancellationToken cancellationToken = default) =>
            rideApps.GetAllAsync(cancellationToken);
    }
}
