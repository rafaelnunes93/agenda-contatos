using Agenda.Domain.Common;

namespace Agenda.Domain.Contacts;

public interface IContactRepository
{
    Task<Contact?> GetByIdAsync(Guid id, Guid ownerId, CancellationToken cancellationToken);

    Task<bool> EmailInUseAsync(Guid ownerId, Email email, Guid? ignoredContactId, CancellationToken cancellationToken);

    void Add(Contact contact);

    void Remove(Contact contact);
}
