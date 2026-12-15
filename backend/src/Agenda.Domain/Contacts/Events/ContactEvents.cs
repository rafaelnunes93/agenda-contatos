using Agenda.Domain.Abstractions;

namespace Agenda.Domain.Contacts.Events;

public sealed record ContactCreated(Guid ContactId, Guid OwnerId, DateTime OccurredOnUtc) : IDomainEvent;

public sealed record ContactUpdated(Guid ContactId, Guid OwnerId, DateTime OccurredOnUtc) : IDomainEvent;

public sealed record ContactDeleted(Guid ContactId, Guid OwnerId, DateTime OccurredOnUtc) : IDomainEvent;
