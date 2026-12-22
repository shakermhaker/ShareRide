using Microsoft.EntityFrameworkCore;
using ShareRide.Application.Abstractions.Persistence;
using ShareRide.Application.Features.RideApps;

namespace ShareRide.Infrastructure.Persistence.Queries
{
    internal sealed class RideAppQueries(ShareRideDbContext dbContext) : IRideAppQueries
    {
        public async Task<IReadOnlyList<RideAppDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
            await dbContext.RideApps
                .OrderBy(a => a.Id)
                .Select(a => new RideAppDto(a.Id, a.Name))
                .ToListAsync(cancellationToken);
    }
}