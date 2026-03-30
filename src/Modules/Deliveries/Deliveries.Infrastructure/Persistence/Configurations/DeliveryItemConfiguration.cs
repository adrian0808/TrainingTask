using Deliveries.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Deliveries.Infrastructure.Persistence.Configurations;

/// <summary>
/// Konfiguracja mapowania encji DeliveryItem dla EF Core.
/// </summary>
internal sealed class DeliveryItemConfiguration : IEntityTypeConfiguration<DeliveryItem>
{
    public void Configure(EntityTypeBuilder<DeliveryItem> builder)
    {
        builder.ToTable("DeliveryItems");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Id)
            .HasColumnName("Id")
            .IsRequired();

        builder.Property(i => i.MaterialId)
            .HasColumnName("MaterialId")
            .IsRequired();

        builder.Property(i => i.Quantity)
            .HasColumnName("Quantity")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property<Guid>("DeliveryId")
            .IsRequired();
    }
}
