using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShareRide.Domain.Entities;
using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Persistence.Configurations
{
    public class RideAppConfiguration : BaseEntityConfiguration<RideApp, int>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<RideApp> builder)
        {
            builder.Property(a => a.Name).HasMaxLength(50);
            builder.HasIndex(a => a.Name).IsUnique().HasFilter("\"IsDeleted\" = false");
        }
    }
}
