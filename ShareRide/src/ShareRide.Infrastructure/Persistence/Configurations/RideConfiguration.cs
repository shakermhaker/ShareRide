using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShareRide.Domain.Entities;
using ShareRide.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Persistence.Configurations
{
    public class RideConfiguration : BaseEntityConfiguration<Ride>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<Ride> builder)
        {
            // --- Konum kolonları ---
            builder.Property(r => r.PickupLocation).HasColumnType("geography(Point, 4326)");
            builder.Property(r => r.DropoffLocation).HasColumnType("geography(Point, 4326)");
            builder.Property(r => r.Route).HasColumnType("geography(LineString, 4326)");

            builder.Property(r => r.PickupAddress).HasMaxLength(500);
            builder.Property(r => r.DropoffAddress).HasMaxLength(500);

            // --- Durum ---
            builder.Property(r => r.Status).HasConversion<string>();
            builder.HasEnumCheckConstraint<Ride, RideStatus>(nameof(Ride.Status));

            // --- İlişkiler ---
            builder.HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(r => r.RideApps)
                .WithOne(ra => ra.Ride)
                .HasForeignKey(ra => ra.RideId)
                .OnDelete(DeleteBehavior.Restrict);

            // EF Core, RideApps listesini doldururken private _rideApps alanını kullansın.
            builder.Navigation(r => r.RideApps).UsePropertyAccessMode(PropertyAccessMode.Field);

            // --- Index'ler ---
            builder.HasIndex(r => r.PickupLocation).HasMethod("gist");
            builder.HasIndex(r => r.DropoffLocation).HasMethod("gist");
            builder.HasIndex(r => r.Route).HasMethod("gist");

            // Eşleştirme sorgusu sadece partner arayan talepleri tarar.
            builder.HasIndex(r => r.DepartureTime)
                .HasFilter("\"Status\" = 'Searching' AND \"IsDeleted\" = false");

            // --- Optimistic concurrency (PostgreSQL'in xmin sistem kolonu) ---
            builder.Property<uint>("Version").IsRowVersion();
        }
    }
}
