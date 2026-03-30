using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Deliveries.Infrastructure.Persistence.Outbox;

internal sealed class DeliveryOutboxMessageConfiguration : IEntityTypeConfiguration<DeliveryOutboxMessage>
{
    public void Configure(EntityTypeBuilder<DeliveryOutboxMessage> builder)
    {
        builder.ToTable("OutboxMessages");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.EventType).HasMaxLength(512).IsRequired();
        builder.Property(e => e.Payload).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();
        builder.HasIndex(e => e.ProcessedAt);
    }
}
