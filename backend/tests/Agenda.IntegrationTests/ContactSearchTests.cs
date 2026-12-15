using System.Net;
using System.Net.Http.Json;
using Agenda.Application.Common;
using Agenda.Application.Contacts;
using Agenda.IntegrationTests.Infrastructure;

namespace Agenda.IntegrationTests;

[Collection(ApiCollection.Name)]
public class ContactSearchTests(ApiFactory factory) : IAsyncLifetime
{
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        _client = await factory.CreateAuthenticatedClientAsync();

        await _client.CreateContactAsync("João Pedro Lacerda", "jp.lacerda@exemplo.com", "(19) 99230-8871");
        await _client.CreateContactAsync("bruno carvalho", "bruno@carvalho.adv.br", "(21) 99632-0187");
        await _client.CreateContactAsync("Álvaro Reis", "alvaro.reis@exemplo.com", "(48) 99112-7365");
        await _client.CreateContactAsync("Joana Prates", "joana@prates.com.br", "(51) 3221-4455");
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Search_ShouldListTheAgendaSortedByName_ByDefault()
    {
        var page = await SearchAsync(string.Empty);

        page.Items.Select(contact => contact.Name)
            .Should().Equal("Álvaro Reis", "bruno carvalho", "Joana Prates", "João Pedro Lacerda");
        page.Should().BeEquivalentTo(new { Page = 1, PageSize = 10, TotalItems = 4, TotalPages = 1 });
    }

    [Theory]
    [InlineData("joao", "João Pedro Lacerda")]
    [InlineData("ÁLVARO", "Álvaro Reis")]
    [InlineData("alvaro", "Álvaro Reis")]
    [InlineData("carvalho.adv", "bruno carvalho")]
    [InlineData("(48) 99112", "Álvaro Reis")]
    [InlineData("32214455", "Joana Prates")]
    public async Task Search_ShouldMatchNameEmailOrPhone(string term, string expectedName)
    {
        var page = await SearchAsync($"search={Uri.EscapeDataString(term)}");

        page.Items.Should().ContainSingle().Which.Name.Should().Be(expectedName);
    }

    [Theory]
    [InlineData("%")]
    [InlineData("_")]
    [InlineData("zzz")]
    public async Task Search_ShouldTreatWildcardsAsText(string term)
    {
        var page = await SearchAsync($"search={Uri.EscapeDataString(term)}");

        page.Items.Should().BeEmpty();
        page.TotalItems.Should().Be(0);
    }

    [Fact]
    public async Task Search_ShouldPaginate()
    {
        var page = await SearchAsync("page=2&pageSize=3");

        page.Items.Should().ContainSingle().Which.Name.Should().Be("João Pedro Lacerda");
        page.Should().BeEquivalentTo(new { Page = 2, PageSize = 3, TotalItems = 4, TotalPages = 2 });
    }

    [Fact]
    public async Task Search_ShouldSortByRequestedField()
    {
        var byEmailDescending = await SearchAsync("sortBy=email&sortDirection=desc");
        var newestFirst = await SearchAsync("sortBy=createdAt&sortDirection=desc");

        byEmailDescending.Items.Select(contact => contact.Email).Should().BeInDescendingOrder();
        newestFirst.Items.First().Name.Should().Be("Joana Prates");
    }

    [Theory]
    [InlineData("page=0")]
    [InlineData("pageSize=0")]
    [InlineData("pageSize=101")]
    [InlineData("sortBy=password")]
    public async Task Search_ShouldRejectInvalidParameters(string queryString)
    {
        var response = await _client.GetAsync($"api/v1/contacts?{queryString}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Search_ShouldOnlySeeTheUsersOwnAgenda()
    {
        var otherClient = await factory.CreateAuthenticatedClientAsync();

        var page = await otherClient.GetFromJsonAsync<PagedResult<ContactResponse>>("api/v1/contacts");

        page!.Items.Should().BeEmpty();
    }

    private async Task<PagedResult<ContactResponse>> SearchAsync(string queryString) =>
        (await _client.GetFromJsonAsync<PagedResult<ContactResponse>>($"api/v1/contacts?{queryString}"))!;
}
