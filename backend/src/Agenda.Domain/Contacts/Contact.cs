using Agenda.Domain.Abstractions;
using Agenda.Domain.Common;
using Agenda.Domain.Contacts.Events;

namespace Agenda.Domain.Contacts;

public sealed class Contact : AggregateRoot
{
    private Contact(Guid id, Guid ownerId, PersonName name, Email email, PhoneNumber phone, DateTime createdAtUtc)
        : base(id)
    {
        OwnerId = ownerId;
        Name = name;
        Email = email;
        Phone = phone;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid OwnerId { get; private set; }

    public PersonName Name { get; private set; }

    public Email Email { get; private set; }

    public PhoneNumber Phone { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    public static Contact Create(Guid ownerId, PersonName name, Email email, PhoneNumber phone, DateTime utcNow)
    {
        var contact = new Contact(Guid.CreateVersion7(), ownerId, name, email, phone, utcNow);

        contact.Raise(new ContactCreated(contact.Id, ownerId, utcNow));

        return contact;
    }

    public void Update(PersonName name, Email email, PhoneNumber phone, DateTime utcNow)
    {
        if (Name == name && Email == email && Phone == phone)
        {
            return;
        }

        Name = name;
        Email = email;
        Phone = phone;
        UpdatedAtUtc = utcNow;

        Raise(new ContactUpdated(Id, OwnerId, utcNow));
    }

    public void Delete(DateTime utcNow) => Raise(new ContactDeleted(Id, OwnerId, utcNow));
}
