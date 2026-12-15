using System.Text.Json;
using Agenda.Domain.Abstractions;

namespace Agenda.Infrastructure.Outbox;

internal sealed class OutboxMessage
{
    private OutboxMessage(Guid id, string name, string payload, DateTime occurredOnUtc)
    {
        Id = id;
        Name = name;
        Payload = payload;
        OccurredOnUtc = occurredOnUtc;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string Payload { get; private set; }

    public DateTime OccurredOnUtc { get; private set; }

    public DateTime? ProcessedOnUtc { get; private set; }

    public static OutboxMessage From(IDomainEvent domainEvent) =>
        new(
            Guid.CreateVersion7(),
            EventNames.For(domainEvent),
            JsonSerializer.Serialize(domainEvent, domainEvent.GetType(), JsonSerializerOptions.Web),
            domainEvent.OccurredOnUtc);

    public void MarkAsProcessed(DateTime utcNow) => ProcessedOnUtc = utcNow;
}
