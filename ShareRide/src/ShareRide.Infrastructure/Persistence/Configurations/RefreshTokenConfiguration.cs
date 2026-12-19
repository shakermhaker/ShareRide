using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShareRide.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Persistence.Configurations
{
    public class RefreshTokenConfiguration : BaseEntityConfiguration<RefreshToken>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.Property(r => r.DeviceInfo).HasMaxLength(RefreshToken.DeviceInfoMaxLength);

            builder.HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Refresh: "Bu hash'e sahip token'ı bul."
            builder.HasIndex(r => r.TokenHash).IsUnique();

            // Tüm cihazlardan çıkış: "Bu kullanıcının bütün token'ları."
            builder.HasIndex(r => r.UserId);
        }
    }
}
