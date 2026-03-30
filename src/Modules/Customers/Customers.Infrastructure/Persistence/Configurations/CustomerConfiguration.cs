using Customers.Domain.Models;
using Customers.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Customers.Infrastructure.Persistence.Configurations;

/// <summary>
/// Konfiguracja mapowania encji Customer dla EF Core.
/// </summary>
internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("Id")
            .IsRequired();

        builder.Property(c => c.FirstName)
            .HasColumnName("FirstName")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.LastName)
            .HasColumnName("LastName")
            .HasMaxLength(100)
            .IsRequired();

        // Value Object: Pesel - mapowany jako owned type z jedną kolumną
        builder.OwnsOne(c => c.Pesel, pesel =>
        {
            pesel.Property(p => p.Value)
                .HasColumnName("Pesel")
                .HasMaxLength(11)
                .IsRequired();
            
            pesel.HasIndex(p => p.Value)
                .IsUnique()
                .HasDatabaseName("IX_Customers_Pesel");
        });

        // Value Object: Email - mapowany jako owned type z jedną kolumną
        builder.OwnsOne(c => c.Email, email =>
        {
            email.Property(e => e.Value)
                .HasColumnName("Email")
                .HasMaxLength(255)
                .IsRequired();
            
            email.HasIndex(e => e.Value)
                .IsUnique()
                .HasDatabaseName("IX_Customers_Email");
        });

        // Value Object: PhoneNumber - mapowany jako owned type z jedną kolumną
        builder.OwnsOne(c => c.PhoneNumber, phone =>
        {
            phone.Property(p => p.Value)
                .HasColumnName("PhoneNumber")
                .HasMaxLength(50)
                .IsRequired();
        });

        // Value Object: Address - mapowany jako owned type z wieloma kolumnami
        builder.OwnsOne(c => c.Address, address =>
        {
            address.Property(a => a.Street)
                .HasColumnName("Street")
                .HasMaxLength(200)
                .IsRequired();

            address.Property(a => a.City)
                .HasColumnName("City")
                .HasMaxLength(100)
                .IsRequired();

            address.Property(a => a.PostalCode)
                .HasColumnName("PostalCode")
                .HasMaxLength(20)
                .IsRequired();
        });

        builder.Property(c => c.DeliveryCount)
            .HasColumnName("DeliveryCount")
            .IsRequired();

        builder.Property(c => c.IsDeleted)
            .HasColumnName("IsDeleted")
            .HasDefaultValue(false)
            .IsRequired();
    }
}
