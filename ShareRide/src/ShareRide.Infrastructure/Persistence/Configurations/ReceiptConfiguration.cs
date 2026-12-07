using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShareRide.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Persistence.Configurations
{
    public class ReceiptConfiguration : BaseEntityConfiguration<Receipt>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<Receipt> builder)
        {
            builder.Property(r => r.FilePath).HasMaxLength(500);

            builder.HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Her kullanıcının her eşleşmede tek geçerli dekontu olur.
            builder.HasIndex(r => new { r.MatchedRideId, r.UserId })
                .IsUnique()
                .HasFilter("\"IsDeleted\" = false");
        }
    }
}
