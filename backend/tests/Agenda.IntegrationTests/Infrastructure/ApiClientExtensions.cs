using System.Net.Http.Headers;
using System.Net.Http.Json;
using Agenda.Api.Contracts;
using Agenda.Application.Users;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Agenda.IntegrationTests.Infrastructure;

internal static class ApiClientExtensions
{
    public const string Password = "Senha@123";

    public static string NewEmail() => $"{Guid.NewGuid():N}@teste.com";

    public static async Task<AuthResponse> RegisterAsync(this HttpClient client, string? email = null)
    {
        var request = new RegisterRequest("Pessoa de Teste", email ?? NewEmail(), Password);

        var response = await client.PostAsJsonAsync("api/v1/auth/register", request);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<AuthResponse>())!;
    }

    public static async Task<HttpClient> CreateAuthenticatedClientAsync(this WebApplicationFactory<Program> factory)
    {
        var client = factory.CreateClient();
        var auth = await client.RegisterAsync();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);

        return client;
    }

    public static async Task<Guid> CreateContactAsync(this HttpClient client, string name, string email, string phone)
    {
        var response = await client.PostAsJsonAsync("api/v1/contacts", new SaveContactRequest(name, email, phone));
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<CreatedResponse>())!.Id;
    }
}
