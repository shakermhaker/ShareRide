using Microsoft.AspNetCore.Mvc;
using ShareRide.Application.Features.RideApps;

namespace ShareRide.API.Controllers
{
    [ApiController]
    [Route("api/ride-apps")]
    public sealed class RideAppsController(GetRideAppsHandler getRideAppsHandler) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
            Ok(await getRideAppsHandler.Handle(cancellationToken));
    }
}
