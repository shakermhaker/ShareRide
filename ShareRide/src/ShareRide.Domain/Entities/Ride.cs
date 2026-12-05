using NetTopologySuite.Geometries;
using ShareRide.Domain.Common;
using ShareRide.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Domain.Entities
{
    public class Ride : BaseEntity
    {
        public const int Srid = 4326; // WGS 84: GPS ve Google Maps'in kullandığı koordinat sistemi

        private readonly List<RideRideApp> _rideApps = new();

        public Guid UserId { get; private set; }
        public User User { get; private set; } = default!;

        public Point PickupLocation { get; private set; } = default!;
        public string PickupAddress { get; private set; } = default!;
        public string? PickupPlaceId { get; private set; }

        public Point DropoffLocation { get; private set; } = default!;
        public string DropoffAddress { get; private set; } = default!;
        public string? DropoffPlaceId { get; private set; }

        public LineString Route { get; private set; } = default!;

        public DateTime DepartureTime { get; private set; }
        public bool IsScheduled { get; private set; }
        public RideStatus Status { get; private set; }

        public IReadOnlyCollection<RideRideApp> RideApps => _rideApps;

        private Ride() { }

        public Ride(
            Guid userId,
            Point pickupLocation, string pickupAddress, string? pickupPlaceId,
            Point dropoffLocation, string dropoffAddress, string? dropoffPlaceId,
            LineString route,
            DateTime? scheduledDepartureTime,
            IEnumerable<int> rideAppIds)
        {
            ArgumentNullException.ThrowIfNull(pickupLocation);
            ArgumentNullException.ThrowIfNull(dropoffLocation);
            ArgumentNullException.ThrowIfNull(route);
            ArgumentException.ThrowIfNullOrWhiteSpace(pickupAddress);
            ArgumentException.ThrowIfNullOrWhiteSpace(dropoffAddress);

            if (pickupLocation.SRID != Srid || dropoffLocation.SRID != Srid || route.SRID != Srid)
                throw new ArgumentException($"Konumlar SRID {Srid} olmalı.");

            if (scheduledDepartureTime.HasValue && scheduledDepartureTime.Value <= DateTime.UtcNow)
                throw new ArgumentException("İleri tarihli talebin zamanı gelecekte olmalı.");

            var appIds = rideAppIds.Distinct().ToList();
            if (appIds.Count == 0)
                throw new ArgumentException("En az bir taksi uygulaması seçilmeli.");

            UserId = userId;
            PickupLocation = pickupLocation;
            PickupAddress = pickupAddress.Trim();
            PickupPlaceId = pickupPlaceId;
            DropoffLocation = dropoffLocation;
            DropoffAddress = dropoffAddress.Trim();
            DropoffPlaceId = dropoffPlaceId;
            Route = route;

            IsScheduled = scheduledDepartureTime.HasValue;
            DepartureTime = scheduledDepartureTime ?? DateTime.UtcNow;
            Status = RideStatus.Searching;

            foreach (var appId in appIds)
                _rideApps.Add(new RideRideApp(Id, appId));
        }

        public void MarkAsMatched()
        {
            if (Status != RideStatus.Searching)
                throw new InvalidOperationException("Sadece partner arayan bir talep eşleşebilir.");

            Status = RideStatus.Matched;
        }

        // Partner eşleşmeyi iptal ettiğinde, bu talep yeniden aramaya döner.
        public void ReturnToSearching()
        {
            if (Status != RideStatus.Matched)
                throw new InvalidOperationException("Sadece eşleşmiş bir talep yeniden aramaya dönebilir.");

            Status = RideStatus.Searching;
        }

        public void Complete()
        {
            if (Status != RideStatus.Matched)
                throw new InvalidOperationException("Sadece eşleşmiş bir talep tamamlanabilir.");

            Status = RideStatus.Completed;
        }

        public void Cancel()
        {
            if (Status is RideStatus.Completed or RideStatus.Cancelled)
                throw new InvalidOperationException("Tamamlanmış ya da iptal edilmiş talep iptal edilemez.");

            Status = RideStatus.Cancelled;
        }
    }
}
