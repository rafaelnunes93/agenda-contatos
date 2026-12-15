using Agenda.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agenda.Infrastructure.Persistence.Configurations;

internal sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("outbox_messages");

        builder.HasKey(message => message.Id);
        builder.Property(message => message.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Property(message => message.Name).HasColumnName("name").HasMaxLength(100);
        builder.Property(message => message.Payload).HasColumnName("payload").HasColumnType("jsonb");
        builder.Property(message => message.OccurredOnUtc).HasColumnName("occurred_on");
        builder.Property(message => message.ProcessedOnUtc).HasColumnName("processed_on");

        builder.HasIndex(message => message.OccurredOnUtc)
            .HasFilter("processed_on IS NULL")
            .HasDatabaseName("ix_outbox_messages_pending");
    }
}
