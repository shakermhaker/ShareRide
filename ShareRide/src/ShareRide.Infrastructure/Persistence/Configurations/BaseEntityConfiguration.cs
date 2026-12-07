using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShareRide.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Persistence.Configurations
{
    public abstract class BaseEntityConfiguration<TEntity, TId> : IEntityTypeConfiguration<TEntity>
    where TEntity : BaseEntity<TId>
    {
        public void Configure(EntityTypeBuilder<TEntity> builder)
        {
            builder.HasKey(e => e.Id);
            ConfigureId(builder);

            // Soft delete: Silinmiş kayıtlar her sorguda otomatik olarak gizlenir.
            builder.HasQueryFilter(e => !e.IsDeleted);

            ConfigureEntity(builder);
        }

        protected virtual void ConfigureId(EntityTypeBuilder<TEntity> builder) { }

        protected abstract void ConfigureEntity(EntityTypeBuilder<TEntity> builder);
    }

    public abstract class BaseEntityConfiguration<TEntity> : BaseEntityConfiguration<TEntity, Guid>
        where TEntity : BaseEntity
    {
        // Id'yi uygulama üretiyor (Guid v7), EF Core üretmemeli.
        protected override void ConfigureId(EntityTypeBuilder<TEntity> builder)
            => builder.Property(e => e.Id).ValueGeneratedNever();
    }
}
