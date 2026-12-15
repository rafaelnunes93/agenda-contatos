using Agenda.Domain.Common;
using Agenda.Domain.Contacts;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Infrastructure.Persistence.Repositories;

internal sealed class ContactRepository(AgendaDbContext dbContext) : IContactRepository
{
    public Task<Contact?> GetByIdAsync(Guid id, Guid ownerId, CancellationToken cancellationToken) =>
        dbContext.Contacts.FirstOrDefaultAsync(
            contact => contact.Id == id && contact.OwnerId == ownerId,
            cancellationToken);

    public Task<bool> EmailInUseAsync(
        Guid ownerId,
        Email email,
        Guid? ignoredContactId,
        CancellationToken cancellationToken) =>
        dbContext.Contacts.AnyAsync(
            contact => contact.OwnerId == ownerId
                && contact.Email == email
                && (ignoredContactId == null || contact.Id != ignoredContactId),
            cancellationToken);

    public void Add(Contact contact) => dbContext.Contacts.Add(contact);

    public void Remove(Contact contact) => dbContext.Contacts.Remove(contact);
}
