using System.Text.Json;
using Agenda.Domain.Abstractions;
using Agenda.Domain.Contacts.Events;
using Agenda.Infrastructure.Outbox;

namespace Agenda.UnitTests.Infrastructure;

public class OutboxMessageTests
{
    [Fact]
    public void From_ShouldSerializeTheEventUnderItsPublicName()
    {
        var domainEvent = new ContactCreated(Guid.NewGuid(), Guid.NewGuid(), Some.Moment);

        var message = OutboxMessage.From(domainEvent);

        message.Name.Should().Be("contact.created");
        message.OccurredOnUtc.Should().Be(Some.Moment);
        message.ProcessedOnUtc.Should().BeNull();

        using var payload = JsonDocument.Parse(message.Payload);
        payload.RootElement.GetProperty("contactId").GetGuid().Should().Be(domainEvent.ContactId);
        payload.RootElement.GetProperty("ownerId").GetGuid().Should().Be(domainEvent.OwnerId);
    }

    [Theory]
    [MemberData(nameof(ContactEvents))]
    public void From_ShouldKnowEveryContactEvent(IDomainEvent domainEvent, string expectedName)
    {
        OutboxMessage.From(domainEvent).Name.Should().Be(expectedName);
    }

    [Fact]
    public void From_ShouldRejectEventsWithoutAPublicName()
    {
        var act = () => OutboxMessage.From(new UnmappedEvent(Some.Moment));

        act.Should().Throw<InvalidOperationException>();
    }

    public static TheoryData<IDomainEvent, string> ContactEvents() => new()
    {
        { new ContactCreated(Guid.NewGuid(), Guid.NewGuid(), Some.Moment), "contact.created" },
        { new ContactUpdated(Guid.NewGuid(), Guid.NewGuid(), Some.Moment), "contact.updated" },
        { new ContactDeleted(Guid.NewGuid(), Guid.NewGuid(), Some.Moment), "contact.deleted" }
    };

    private sealed record UnmappedEvent(DateTime OccurredOnUtc) : IDomainEvent;
}
