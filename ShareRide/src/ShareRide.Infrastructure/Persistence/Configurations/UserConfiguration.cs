using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShareRide.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using ShareRide.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : BaseEntityConfiguration<User>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<User> builder)
        {
            builder.Property(u => u.FirstName).HasMaxLength(100);
            builder.Property(u => u.LastName).HasMaxLength(100);
            builder.Property(u => u.Email).HasMaxLength(254);
            builder.Property(u => u.PhoneNumber).HasMaxLength(20);

            builder.Property(u => u.PreferredLanguage).HasConversion<string>();
            builder.HasEnumCheckConstraint<User, Language>(nameof(User.PreferredLanguage));

            builder.HasIndex(u => u.Email).IsUnique().HasFilter("\"IsDeleted\" = false");
            builder.HasIndex(u => u.PhoneNumber).IsUnique().HasFilter("\"IsDeleted\" = false");
        }
    }
}
