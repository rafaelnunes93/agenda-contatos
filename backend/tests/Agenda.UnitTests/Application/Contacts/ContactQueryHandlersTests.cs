using Agenda.Application.Abstractions.Authentication;
using Agenda.Application.Common;
using Agenda.Application.Contacts;
using Agenda.Application.Contacts.GetById;
using Agenda.Application.Contacts.Search;
using Agenda.Domain.Contacts;
using NSubstitute;

namespace Agenda.UnitTests.Application.Contacts;

public class ContactQueryHandlersTests
{
    private static readonly Guid OwnerId = Guid.NewGuid();
    private static readonly ContactResponse Marina = new(
        Guid.NewGuid(), "Marina Duarte", "marina@exemplo.com", "11988887777", Some.Moment, null);

    private readonly IContactQueries _queries = Substitute.For<IContactQueries>();
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();

    public ContactQueryHandlersTests() => _currentUser.Id.Returns(OwnerId);

    [Fact]
    public async Task GetById_ShouldReturnContact_WhenItBelongsToTheUser()
    {
        _queries.GetByIdAsync(Marina.Id, OwnerId, Arg.Any<CancellationToken>()).Returns(Marina);
        var handler = new GetContactByIdQueryHandler(_queries, _currentUser);

        var result = await handler.Handle(new GetContactByIdQuery(Marina.Id), CancellationToken.None);

        result.Value.Should().Be(Marina);
    }

    [Fact]
    public async Task GetById_ShouldFail_WhenContactDoesNotExist()
    {
        var handler = new GetContactByIdQueryHandler(_queries, _currentUser);

        var result = await handler.Handle(new GetContactByIdQuery(Guid.NewGuid()), CancellationToken.None);

        result.Error.Should().Be(ContactErrors.NotFound);
    }

    [Fact]
    public async Task Search_ShouldQueryOnlyTheUsersAgenda()
    {
        var query = new SearchContactsQuery("mari", 1, 10, ContactSortField.Name, SortDirection.Asc);
        var page = new PagedResult<ContactResponse>([Marina], 1, 10, 1);
        _queries.SearchAsync(OwnerId, query, Arg.Any<CancellationToken>()).Returns(page);
        var handler = new SearchContactsQueryHandler(_queries, _currentUser);

        var result = await handler.Handle(query, CancellationToken.None);

        result.Value.Should().BeSameAs(page);
    }

    [Theory]
    [InlineData(0, 10, 0)]
    [InlineData(1, 10, 1)]
    [InlineData(10, 10, 1)]
    [InlineData(11, 10, 2)]
    [InlineData(95, 20, 5)]
    public void PagedResult_ShouldComputeTotalPages(int totalItems, int pageSize, int expectedPages)
    {
        new PagedResult<ContactResponse>([], 1, pageSize, totalItems).TotalPages.Should().Be(expectedPages);
    }
}
