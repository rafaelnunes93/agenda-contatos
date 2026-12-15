using Agenda.Domain.Contacts.Events;

namespace Agenda.UnitTests.Domain;

public class ContactTests
{
    private static readonly DateTime CreatedAt = new(2026, 3, 10, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime LaterOn = CreatedAt.AddDays(2);

    [Fact]
    public void Create_ShouldRaiseContactCreated()
    {
        var ownerId = Guid.NewGuid();

        var contact = Some.Contact(ownerId, utcNow: CreatedAt);

        contact.Id.Should().NotBeEmpty();
        contact.OwnerId.Should().Be(ownerId);
        contact.CreatedAtUtc.Should().Be(CreatedAt);
        contact.UpdatedAtUtc.Should().BeNull();
        contact.DomainEvents.Should().ContainSingle()
            .Which.Should().Be(new ContactCreated(contact.Id, ownerId, CreatedAt));
    }

    [Fact]
    public void Update_ShouldChangeDataAndRaiseContactUpdated()
    {
        var contact = Some.Contact(utcNow: CreatedAt);
        contact.ClearDomainEvents();

        contact.Update(Some.Name("Marina Duarte Lima"), Some.Email("marina.lima@exemplo.com"), contact.Phone, LaterOn);

        contact.Name.Value.Should().Be("Marina Duarte Lima");
        contact.Email.Value.Should().Be("marina.lima@exemplo.com");
        contact.UpdatedAtUtc.Should().Be(LaterOn);
        contact.DomainEvents.Should().ContainSingle()
            .Which.Should().Be(new ContactUpdated(contact.Id, contact.OwnerId, LaterOn));
    }

    [Fact]
    public void Update_ShouldDoNothing_WhenDataIsUnchanged()
    {
        var contact = Some.Contact(utcNow: CreatedAt);
        contact.ClearDomainEvents();

        contact.Update(contact.Name, contact.Email, contact.Phone, LaterOn);

        contact.UpdatedAtUtc.Should().BeNull();
        contact.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void Delete_ShouldRaiseContactDeleted()
    {
        var contact = Some.Contact(utcNow: CreatedAt);
        contact.ClearDomainEvents();

        contact.Delete(LaterOn);

        contact.DomainEvents.Should().ContainSingle()
            .Which.Should().Be(new ContactDeleted(contact.Id, contact.OwnerId, LaterOn));
    }
}
