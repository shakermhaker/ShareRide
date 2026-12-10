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

            var seededAt = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
                new { Id = 1, Name = "Martı", CreatedAt = seededAt, IsDeleted = false },
                new { Id = 2, Name = "Uber", CreatedAt = seededAt, IsDeleted = false },
                new { Id = 3, Name = "Yandex Go", CreatedAt = seededAt, IsDeleted = false },
                new { Id = 4, Name = "BiTaksi", CreatedAt = seededAt, IsDeleted = false },
                new { Id = 5, Name = "iTaksi", CreatedAt = seededAt, IsDeleted = false }
            );
        }
    }
}
