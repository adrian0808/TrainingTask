using Deliveries.Domain;
using Deliveries.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Deliveries.Infrastructure.Persistence.Configurations;

/// <summary>
/// Konfiguracja mapowania encji Delivery dla EF Core.
/// </summary>
internal sealed class DeliveryConfiguration : IEntityTypeConfiguration<Delivery>
{
    public void Configure(EntityTypeBuilder<Delivery> builder)
    {
        builder.ToTable("Deliveries");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id)
            .HasColumnName("Id")
            .IsRequired();

        builder.Property(d => d.CustomerId)
            .HasColumnName("CustomerId")
            .IsRequired();

        builder.Property(d => d.DeliveryDate)
            .HasColumnName("DeliveryDate")
            .IsRequired();

        builder.Property(d => d.Status)
            .HasColumnName("Status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasMany(d => d.Items)
            .WithOne()
            .HasForeignKey("DeliveryId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(d => d.Items).HasField("_items");
    }
}
