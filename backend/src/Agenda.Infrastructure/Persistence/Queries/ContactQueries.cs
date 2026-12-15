using System.Text;
using Agenda.Application.Common;
using Agenda.Application.Contacts;
using Agenda.Application.Contacts.Search;
using Dapper;
using Npgsql;

namespace Agenda.Infrastructure.Persistence.Queries;

internal sealed class ContactQueries(NpgsqlDataSource dataSource) : IContactQueries
{
    private const string Columns = "id, name, email, phone, created_at AS CreatedAt, updated_at AS UpdatedAt";
    private const int MinPhoneDigits = 3;

    public async Task<ContactResponse?> GetByIdAsync(Guid id, Guid ownerId, CancellationToken cancellationToken)
    {
        const string sql = $"SELECT {Columns} FROM contacts WHERE id = @id AND owner_id = @ownerId";

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<ContactResponse>(
            new CommandDefinition(sql, new { id, ownerId }, cancellationToken: cancellationToken));
    }

    public async Task<PagedResult<ContactResponse>> SearchAsync(
        Guid ownerId,
        SearchContactsQuery query,
        CancellationToken cancellationToken)
    {
        var parameters = new DynamicParameters(new
        {
            ownerId,
            limit = query.PageSize,
            offset = (query.Page - 1) * query.PageSize
        });

        var filter = BuildFilter(query.Search, parameters);

        var sql = $"""
            SELECT count(*)::int FROM contacts WHERE {filter};

            SELECT {Columns}
            FROM contacts
            WHERE {filter}
            ORDER BY {OrderBy(query)}, id
            LIMIT @limit OFFSET @offset;
            """;

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var reader = await connection.QueryMultipleAsync(
            new CommandDefinition(sql, parameters, cancellationToken: cancellationToken));

        var totalItems = await reader.ReadSingleAsync<int>();
        var items = (await reader.ReadAsync<ContactResponse>()).AsList();

        return new PagedResult<ContactResponse>(items, query.Page, query.PageSize, totalItems);
    }

    private static string BuildFilter(string? search, DynamicParameters parameters)
    {
        var filter = new StringBuilder("owner_id = @ownerId");
        var term = search?.Trim();

        if (string.IsNullOrEmpty(term))
        {
            return filter.ToString();
        }

        filter.Append(" AND (unaccent(name) ILIKE unaccent(@pattern) OR email ILIKE @pattern");
        parameters.Add("pattern", $"%{EscapeLike(term)}%");

        var digits = string.Concat(term.Where(char.IsAsciiDigit));

        if (digits.Length >= MinPhoneDigits)
        {
            filter.Append(" OR phone LIKE @phonePattern");
            parameters.Add("phonePattern", $"%{digits}%");
        }

        return filter.Append(')').ToString();
    }

    private static string OrderBy(SearchContactsQuery query)
    {
        var column = query.SortBy switch
        {
            ContactSortField.Email => "email",
            ContactSortField.CreatedAt => "created_at",
            _ => "lower(unaccent(name))"
        };

        return query.SortDirection == SortDirection.Desc ? $"{column} DESC" : $"{column} ASC";
    }

    private static string EscapeLike(string term) =>
        term.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
}
