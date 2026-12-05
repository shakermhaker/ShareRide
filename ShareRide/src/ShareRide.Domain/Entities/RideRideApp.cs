using ShareRide.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Domain.Entities
{
    public class RideRideApp : BaseEntity
    {
        public Guid RideId { get; private set; }
        public Ride Ride { get; private set; } = default!;

        public int RideAppId { get; private set; }
        public RideApp RideApp { get; private set; } = default!;

        private RideRideApp() { }

        // internal: Sadece Domain projesi içinden, yani Ride tarafından oluşturulabilir.
        internal RideRideApp(Guid rideId, int rideAppId)
        {
            RideId = rideId;
            RideAppId = rideAppId;
        }
    }
}
