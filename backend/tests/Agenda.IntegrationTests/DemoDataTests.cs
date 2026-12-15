using System.Net.Http.Headers;
using System.Net.Http.Json;
using Agenda.Api.Contracts;
using Agenda.Application.Common;
using Agenda.Application.Contacts;
using Agenda.Application.Users;
using Agenda.Infrastructure.Persistence;
using Agenda.IntegrationTests.Infrastructure;

namespace Agenda.IntegrationTests;

public class DemoDataTests : IAsyncLifetime
{
    private const int DemoContacts = 30;

    private readonly ApiFactory _factory = new() { SeedDemoData = true, RunOutboxProcessor = true };

    public Task InitializeAsync() => _factory.InitializeAsync();

    public Task DisposeAsync() => ((IAsyncLifetime)_factory).DisposeAsync();

    [Fact]
    public async Task Startup_ShouldSeedTheDemoAgendaOnlyOnce()
    {
        var client = await SignInAsDemoAsync();
        await _factory.Services.InitializeDatabaseAsync();

        var page = await client.GetFromJsonAsync<PagedResult<ContactResponse>>("api/v1/contacts?pageSize=50");

        page!.TotalItems.Should().Be(DemoContacts);
    }

    [Fact]
    public async Task OutboxProcessor_ShouldPublishSeededEventsInTheBackground()
    {
        await SignInAsDemoAsync();

        var deadline = DateTime.UtcNow.AddSeconds(15);

        while (_factory.EventBus.Published.Count < DemoContacts && DateTime.UtcNow < deadline)
        {
            await Task.Delay(100);
        }

        _factory.EventBus.Published.Should().HaveCount(DemoContacts)
            .And.OnlyContain(message => message.Name == "contact.created");
    }

    private async Task<HttpClient> SignInAsDemoAsync()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "api/v1/auth/login", new LoginRequest(DemoDataSeeder.DemoEmail, DemoDataSeeder.DemoPassword));
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);

        return client;
    }
}
