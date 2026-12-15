using Agenda.Application.Abstractions.Messaging;
using Agenda.Application.Common;

namespace Agenda.Application.Contacts.Search;

public sealed record SearchContactsQuery(
    string? Search,
    int Page,
    int PageSize,
    ContactSortField SortBy,
    SortDirection SortDirection) : IQuery<PagedResult<ContactResponse>>;

public enum ContactSortField
{
    Name,
    Email,
    CreatedAt
}
