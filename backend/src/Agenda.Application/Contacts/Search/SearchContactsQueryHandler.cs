using Agenda.Application.Abstractions.Authentication;
using Agenda.Application.Abstractions.Messaging;
using Agenda.Application.Common;
using Agenda.Domain.Abstractions;

namespace Agenda.Application.Contacts.Search;

internal sealed class SearchContactsQueryHandler(IContactQueries queries, ICurrentUser currentUser)
    : IQueryHandler<SearchContactsQuery, PagedResult<ContactResponse>>
{
    public async Task<Result<PagedResult<ContactResponse>>> Handle(
        SearchContactsQuery query,
        CancellationToken cancellationToken) =>
        await queries.SearchAsync(currentUser.Id, query, cancellationToken);
}
