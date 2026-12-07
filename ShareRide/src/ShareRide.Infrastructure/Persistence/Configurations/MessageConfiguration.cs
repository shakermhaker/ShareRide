using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShareRide.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Persistence.Configurations
{
    public class MessageConfiguration : BaseEntityConfiguration<Message>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<Message> builder)
        {
            builder.Property(m => m.Content).HasMaxLength(Message.MaxLength);

            builder.HasOne(m => m.Chat)
                .WithMany()
                .HasForeignKey(m => m.ChatId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.SenderUser)
                .WithMany()
                .HasForeignKey(m => m.SenderUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Sohbet ekranı: "Bu sohbetin mesajlarını zamana göre sıralı getir. **bruh"
            builder.HasIndex(m => new { m.ChatId, m.CreatedAt });
        }
    }
}
