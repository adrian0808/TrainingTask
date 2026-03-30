using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Customers.Infrastructure.Persistence.Outbox;

internal sealed class CustomerOutboxMessageConfiguration : IEntityTypeConfiguration<CustomerOutboxMessage>
{
    public void Configure(EntityTypeBuilder<CustomerOutboxMessage> builder)
    {
        builder.ToTable("OutboxMessages");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.EventType).HasMaxLength(512).IsRequired();
        builder.Property(e => e.Payload).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();
        builder.HasIndex(e => e.ProcessedAt);
    }
}
