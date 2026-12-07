using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShareRide.Domain.Entities;
using ShareRide.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Persistence.Configurations
{
    public class MatchedRideConfiguration : BaseEntityConfiguration<MatchedRide>
    {
        private const string ActiveFilter = "\"Status\" = 'Active' AND \"IsDeleted\" = false";

        protected override void ConfigureEntity(EntityTypeBuilder<MatchedRide> builder)
        {
            builder.Property(m => m.Status).HasConversion<string>();
            builder.HasEnumCheckConstraint<MatchedRide, MatchedRideStatus>(nameof(MatchedRide.Status));

            // --- Aynı tabloya (Rides) giden iki ayrı FK ---
            builder.HasOne(m => m.Ride1)
                .WithMany()
                .HasForeignKey(m => m.Ride1Id)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.Ride2)
                .WithMany()
                .HasForeignKey(m => m.Ride2Id)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.CancelledByUser)
                .WithMany()
                .HasForeignKey(m => m.CancelledByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- Bire bir: Chat ---
            builder.HasOne(m => m.Chat)
                .WithOne(c => c.MatchedRide)
                .HasForeignKey<Chat>(c => c.MatchedRideId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- Bire çok: Receipts (private liste) ---
            builder.HasMany(m => m.Receipts)
                .WithOne(r => r.MatchedRide)
                .HasForeignKey(r => r.MatchedRideId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Navigation(m => m.Receipts).UsePropertyAccessMode(PropertyAccessMode.Field);

            // --- Bir Ride aynı anda sadece bir aktif eşleşmede olabilir ---
            builder.HasIndex(m => m.Ride1Id).IsUnique().HasFilter(ActiveFilter);
            builder.HasIndex(m => m.Ride2Id).IsUnique().HasFilter(ActiveFilter);

            // --- Bir talep kendisiyle eşleşemez ---
            //buradaki kuralları ben düşündüm tabii ki tşk 
            builder.ToTable(t => t.HasCheckConstraint(
                "CK_MatchedRide_DifferentRides", "\"Ride1Id\" <> \"Ride2Id\""));

            builder.Property<uint>("Version").IsRowVersion();
        }
    }
}
