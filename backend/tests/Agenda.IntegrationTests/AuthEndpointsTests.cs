using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Agenda.Api.Contracts;
using Agenda.Application.Users;
using Agenda.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.IntegrationTests;

[Collection(ApiCollection.Name)]
public class AuthEndpointsTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Register_ShouldCreateAccountAndReturnUsableToken()
    {
        var email = ApiClientExtensions.NewEmail();

        var response = await _client.PostAsJsonAsync(
            "api/v1/auth/register", new RegisterRequest("  Rafael   Teste ", email.ToUpperInvariant(), "Senha@123"));

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        auth!.User.Should().BeEquivalentTo(new { Name = "Rafael Teste", Email = email });
        auth.ExpiresAt.Should().BeAfter(DateTime.UtcNow);

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);
        (await _client.GetAsync("api/v1/contacts")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Register_ShouldReturnConflict_WhenEmailIsTaken()
    {
        var existing = await _client.RegisterAsync();

        var response = await _client.PostAsJsonAsync(
            "api/v1/auth/register", new RegisterRequest("Outra Pessoa", existing.User.Email, "Senha@123"));

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem!.Extensions["code"]!.ToString().Should().Be("User.EmailAlreadyRegistered");
    }

    [Fact]
    public async Task Register_ShouldReturnFieldErrors_WhenDataIsInvalid()
    {
        var response = await _client.PostAsJsonAsync(
            "api/v1/auth/register", new RegisterRequest("R", "rafael@", "fraca"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem!.Errors.Keys.Should().BeEquivalentTo("name", "email", "password");
    }

    [Fact]
    public async Task Login_ShouldReturnToken_WhenCredentialsMatch()
    {
        var registered = await _client.RegisterAsync();

        var response = await _client.PostAsJsonAsync(
            "api/v1/auth/login", new LoginRequest(registered.User.Email, ApiClientExtensions.Password));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        auth!.User.Id.Should().Be(registered.User.Id);
        auth.AccessToken.Should().NotBeNullOrWhiteSpace();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Login_ShouldReturnUnauthorized_WithoutRevealingWhichFieldIsWrong(bool knownEmail)
    {
        var email = knownEmail ? (await _client.RegisterAsync()).User.Email : ApiClientExtensions.NewEmail();

        var response = await _client.PostAsJsonAsync("api/v1/auth/login", new LoginRequest(email, "Errada@123"));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem!.Detail.Should().Be("E-mail ou senha inválidos.");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("um.token.qualquer")]
    public async Task Contacts_ShouldRequireAValidToken(string? token)
    {
        if (token is not null)
        {
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        var response = await _client.GetAsync("api/v1/contacts");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Health_ShouldBePublic()
    {
        var response = await _client.GetAsync("health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
