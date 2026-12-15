using Agenda.Application.Common;
using Agenda.Application.Contacts.Search;

namespace Agenda.Application.Contacts;

public interface IContactQueries
{
    Task<ContactResponse?> GetByIdAsync(Guid id, Guid ownerId, CancellationToken cancellationToken);

    Task<PagedResult<ContactResponse>> SearchAsync(
        Guid ownerId,
        SearchContactsQuery query,
        CancellationToken cancellationToken);
}
