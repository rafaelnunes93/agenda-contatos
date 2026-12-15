using Agenda.Application.Common;
using Agenda.Application.Contacts.Search;

namespace Agenda.Api.Contracts;

public sealed record SaveContactRequest(string Name, string Email, string Phone);

public sealed record SearchContactsRequest
{
    public string? Search { get; init; }

    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = 10;

    public ContactSortField SortBy { get; init; } = ContactSortField.Name;

    public SortDirection SortDirection { get; init; } = SortDirection.Asc;

    public SearchContactsQuery ToQuery() => new(Search, Page, PageSize, SortBy, SortDirection);
}

public sealed record CreatedResponse(Guid Id);
