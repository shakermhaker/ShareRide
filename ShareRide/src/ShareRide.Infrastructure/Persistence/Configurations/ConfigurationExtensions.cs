using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Persistence.Configurations
{
    public static class ConfigurationExtensions
    {
        // Örnek çıktı: CHECK ("Status" IN ('Searching', 'Matched', 'Completed', 'Cancelled'))
        public static void HasEnumCheckConstraint<TEntity, TEnum>(
            this EntityTypeBuilder<TEntity> builder, string columnName)
            where TEntity : class
            where TEnum : struct, Enum
        {
            var allowed = string.Join(", ", Enum.GetNames<TEnum>().Select(n => $"'{n}'"));

            builder.ToTable(t => t.HasCheckConstraint(
                $"CK_{typeof(TEntity).Name}_{columnName}",
                $"\"{columnName}\" IN ({allowed})"));
        }
    }
}
