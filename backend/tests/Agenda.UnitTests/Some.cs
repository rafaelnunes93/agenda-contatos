using Agenda.Domain.Common;
using Agenda.Domain.Contacts;
using Agenda.Domain.Users;

namespace Agenda.UnitTests;

internal static class Some
{
    public static readonly DateTime Moment = new(2026, 3, 10, 12, 0, 0, DateTimeKind.Utc);

    public static PersonName Name(string value = "Marina Duarte") => PersonName.Create(value).Value;

    public static Email Email(string value = "marina@exemplo.com") => Agenda.Domain.Common.Email.Create(value).Value;

    public static PhoneNumber Phone(string value = "11988887777") => PhoneNumber.Create(value).Value;

    public static Contact Contact(Guid? ownerId = null, string email = "marina@exemplo.com", DateTime? utcNow = null) =>
        Agenda.Domain.Contacts.Contact.Create(
            ownerId ?? Guid.NewGuid(), Name(), Email(email), Phone(), utcNow ?? Moment);

    public static User User(string email = "rafael@exemplo.com", string passwordHash = "hash") =>
        Agenda.Domain.Users.User.Register(Name("Rafael Teste"), Email(email), passwordHash, Moment);
}
