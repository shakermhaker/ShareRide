using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShareRide.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Persistence.Configurations
{
    public class VerificationCodeConfiguration : BaseEntityConfiguration<VerificationCode>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<VerificationCode> builder)
        {
            builder.HasOne(v => v.User)
                .WithMany()
                .HasForeignKey(v => v.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Giriş: "Bu kullanıcının en son gönderilen kodunu getir."
            builder.HasIndex(v => new { v.UserId, v.CreatedAt });
        }
    }
}
