using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShareRide.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Persistence.Configurations
{
    public class RideRideAppConfiguration : BaseEntityConfiguration<RideRideApp>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<RideRideApp> builder)
        {
            builder.HasOne(ra => ra.RideApp)
                .WithMany()
                .HasForeignKey(ra => ra.RideAppId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(ra => new { ra.RideId, ra.RideAppId })
                .IsUnique()
                .HasFilter("\"IsDeleted\" = false");
        }
    }
}
