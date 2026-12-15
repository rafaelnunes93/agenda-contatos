using Agenda.Domain.Abstractions;
using Agenda.Domain.Contacts.Events;

namespace Agenda.Infrastructure.Outbox;

internal static class EventNames
{
    private static readonly Dictionary<Type, string> Names = new()
    {
        [typeof(ContactCreated)] = "contact.created",
        [typeof(ContactUpdated)] = "contact.updated",
        [typeof(ContactDeleted)] = "contact.deleted"
    };

    public static string For(IDomainEvent domainEvent) =>
        Names.TryGetValue(domainEvent.GetType(), out var name)
            ? name
            : throw new InvalidOperationException($"No event name registered for {domainEvent.GetType().Name}.");
}
