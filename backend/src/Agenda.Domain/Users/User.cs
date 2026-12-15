using Agenda.Domain.Abstractions;
using Agenda.Domain.Common;

namespace Agenda.Domain.Users;

public sealed class User : AggregateRoot
{
    private User(Guid id, PersonName name, Email email, string passwordHash, DateTime createdAtUtc)
        : base(id)
    {
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        CreatedAtUtc = createdAtUtc;
    }

    public PersonName Name { get; private set; }

    public Email Email { get; private set; }

    public string PasswordHash { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static User Register(PersonName name, Email email, string passwordHash, DateTime utcNow) =>
        new(Guid.CreateVersion7(), name, email, passwordHash, utcNow);
}
