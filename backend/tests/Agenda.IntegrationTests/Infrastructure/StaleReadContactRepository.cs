using Agenda.Domain.Common;
using Agenda.Domain.Contacts;

namespace Agenda.IntegrationTests.Infrastructure;

internal sealed class StaleReadContactRepository(IContactRepository inner) : IContactRepository
{
    public Task<Contact?> GetByIdAsync(Guid id, Guid ownerId, CancellationToken cancellationToken) =>
        inner.GetByIdAsync(id, ownerId, cancellationToken);

    public Task<bool> EmailInUseAsync(
        Guid ownerId,
        Email email,
        Guid? ignoredContactId,
        CancellationToken cancellationToken) =>
        Task.FromResult(false);

    public void Add(Contact contact) => inner.Add(contact);

    public void Remove(Contact contact) => inner.Remove(contact);
}
