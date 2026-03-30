using Materials.Domain;
using Materials.Domain.Models;
using Materials.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Materials.Infrastructure.Persistence.Configurations;

/// <summary>
/// Konfiguracja mapowania encji Material dla EF Core.
/// </summary>
internal sealed class MaterialConfiguration : IEntityTypeConfiguration<Material>
{
    public void Configure(EntityTypeBuilder<Material> builder)
    {
        builder.ToTable("Materials");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .HasColumnName("Id")
            .IsRequired();

        builder.Property(m => m.Name)
            .HasColumnName("Name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(m => m.IsActive)
            .HasColumnName("IsActive")
            .IsRequired();

        // Value Object: MaterialCode – owned type, unikalny indeks
        builder.OwnsOne(m => m.Code, code =>
        {
            code.Property(c => c.Value)
                .HasColumnName("Code")
                .HasMaxLength(50)
                .IsRequired();

            code.HasIndex(c => c.Value)
                .IsUnique()
                .HasDatabaseName("IX_Materials_Code");
        });

        // UnitOfMeasure – enum zapisywany jako string
        builder.Property(m => m.Unit)
            .HasColumnName("Unit")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(m => m.TotalQuantityReceived)
            .HasColumnName("TotalQuantityReceived")
            .HasPrecision(18, 4)
            .IsRequired();
    }
}
