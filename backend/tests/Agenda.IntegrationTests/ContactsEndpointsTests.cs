using System.Net;
using System.Net.Http.Json;
using System.Text;
using Agenda.Api.Contracts;
using Agenda.Application.Common;
using Agenda.Application.Contacts;
using Agenda.Domain.Contacts;
using Agenda.Infrastructure.Persistence.Repositories;
using Agenda.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Agenda.IntegrationTests;

[Collection(ApiCollection.Name)]
public class ContactsEndpointsTests(ApiFactory factory) : IAsyncLifetime
{
    private static readonly SaveContactRequest Marina = new("Marina Duarte", "marina@exemplo.com", "(11) 98888-7777");

    private HttpClient _client = null!;

    public async Task InitializeAsync() => _client = await factory.CreateAuthenticatedClientAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Create_ShouldStoreNormalizedContact()
    {
        var request = new SaveContactRequest("  Marina   Duarte ", "Marina@Exemplo.COM", "+55 (11) 98888-7777");

        var response = await _client.PostAsJsonAsync("api/v1/contacts", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<CreatedResponse>();
        response.Headers.Location!.AbsolutePath.Should().Be($"/api/v1/contacts/{created!.Id}");

        var contact = await _client.GetFromJsonAsync<ContactResponse>(response.Headers.Location);
        contact.Should().BeEquivalentTo(new
        {
            created.Id,
            Name = "Marina Duarte",
            Email = "marina@exemplo.com",
            Phone = "11988887777",
            UpdatedAt = (DateTime?)null
        });
        contact!.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task Create_ShouldReturnEveryFieldError_WhenDataIsInvalid()
    {
        var response = await _client.PostAsJsonAsync(
            "api/v1/contacts", new SaveContactRequest("", "marina@", "(10) 98888-7777"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem!.Errors.Should().BeEquivalentTo(new Dictionary<string, string[]>
        {
            ["name"] = ["Informe o nome."],
            ["email"] = ["Informe um e-mail válido."],
            ["phone"] = ["O DDD informado não existe."]
        });
    }

    [Fact]
    public async Task Create_ShouldReturnFieldErrors_WhenFieldsAreMissing()
    {
        var response = await _client.PostAsJsonAsync("api/v1/contacts", new { });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem!.Errors.Keys.Should().BeEquivalentTo("name", "email", "phone");
    }

    [Fact]
    public async Task Create_ShouldReturnConflict_WhenEmailIsAlreadyInTheAgenda()
    {
        await _client.PostAsJsonAsync("api/v1/contacts", Marina);

        var response = await _client.PostAsJsonAsync(
            "api/v1/contacts", Marina with { Name = "Outra Marina", Email = "MARINA@exemplo.com" });

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem!.Extensions["code"]!.ToString().Should().Be("Contact.EmailAlreadyInUse");
    }

    [Fact]
    public async Task Create_ShouldKeepASingleContact_WhenDuplicateRequestsRace()
    {
        var responses = await Task.WhenAll(
            Enumerable.Range(0, 6).Select(_ => _client.PostAsJsonAsync("api/v1/contacts", Marina)));

        responses.Count(response => response.StatusCode == HttpStatusCode.Created).Should().Be(1);
        responses.Count(response => response.StatusCode == HttpStatusCode.Conflict).Should().Be(5);
    }

    [Fact]
    public async Task Create_ShouldNotLeakInternals_WhenTheBodyIsMalformed()
    {
        using var body = new StringContent("""{"name": 42, """, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("api/v1/contacts", body);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var payload = await response.Content.ReadAsStringAsync();
        payload.Should().Contain("Requisição inválida").And.NotContain("Agenda.");
    }

    [Fact]
    public async Task Create_ShouldReturnConflict_WhenOnlyTheUniqueIndexCatchesTheDuplicate()
    {
        await using var staleReads = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.AddScoped<ContactRepository>();
            services.AddScoped<IContactRepository>(provider =>
                new StaleReadContactRepository(provider.GetRequiredService<ContactRepository>()));
        }));
        var client = await staleReads.CreateAuthenticatedClientAsync();
        await client.PostAsJsonAsync("api/v1/contacts", Marina);

        var response = await client.PostAsJsonAsync("api/v1/contacts", Marina);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        var page = await client.GetFromJsonAsync<PagedResult<ContactResponse>>("api/v1/contacts");
        page!.TotalItems.Should().Be(1);
    }

    [Fact]
    public async Task Create_ShouldAllowTheSameEmailInDifferentAgendas()
    {
        var otherClient = await factory.CreateAuthenticatedClientAsync();
        await _client.PostAsJsonAsync("api/v1/contacts", Marina);

        var response = await otherClient.PostAsJsonAsync("api/v1/contacts", Marina);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Update_ShouldChangeContact()
    {
        var id = await _client.CreateContactAsync(Marina.Name, Marina.Email, Marina.Phone);

        var response = await _client.PutAsJsonAsync(
            $"api/v1/contacts/{id}", new SaveContactRequest("Marina D. Lima", "marina.lima@exemplo.com", "(21) 3344-5566"));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var contact = await _client.GetFromJsonAsync<ContactResponse>($"api/v1/contacts/{id}");
        contact.Should().BeEquivalentTo(new
        {
            Name = "Marina D. Lima",
            Email = "marina.lima@exemplo.com",
            Phone = "2133445566"
        });
        contact!.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Update_ShouldAcceptTheContactsOwnEmail()
    {
        var id = await _client.CreateContactAsync(Marina.Name, Marina.Email, Marina.Phone);

        var response = await _client.PutAsJsonAsync($"api/v1/contacts/{id}", Marina with { Name = "Marina Lima" });

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Update_ShouldReturnConflict_WhenEmailBelongsToAnotherContact()
    {
        await _client.CreateContactAsync("Bruno Carvalho", "bruno@exemplo.com", "21996320187");
        var id = await _client.CreateContactAsync(Marina.Name, Marina.Email, Marina.Phone);

        var response = await _client.PutAsJsonAsync($"api/v1/contacts/{id}", Marina with { Email = "bruno@exemplo.com" });

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Update_ShouldReturnNotFound_WhenContactDoesNotExist()
    {
        var response = await _client.PutAsJsonAsync($"api/v1/contacts/{Guid.NewGuid()}", Marina);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_ShouldRemoveContact()
    {
        var id = await _client.CreateContactAsync(Marina.Name, Marina.Email, Marina.Phone);

        var response = await _client.DeleteAsync($"api/v1/contacts/{id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await _client.GetAsync($"api/v1/contacts/{id}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await _client.DeleteAsync($"api/v1/contacts/{id}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Contacts_ShouldBeInvisibleToOtherUsers()
    {
        var id = await _client.CreateContactAsync(Marina.Name, Marina.Email, Marina.Phone);
        var intruder = await factory.CreateAuthenticatedClientAsync();

        var get = await intruder.GetAsync($"api/v1/contacts/{id}");
        var put = await intruder.PutAsJsonAsync($"api/v1/contacts/{id}", Marina with { Name = "Invadido" });
        var delete = await intruder.DeleteAsync($"api/v1/contacts/{id}");

        get.StatusCode.Should().Be(HttpStatusCode.NotFound);
        put.StatusCode.Should().Be(HttpStatusCode.NotFound);
        delete.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var contact = await _client.GetFromJsonAsync<ContactResponse>($"api/v1/contacts/{id}");
        contact!.Name.Should().Be(Marina.Name);
    }
}
