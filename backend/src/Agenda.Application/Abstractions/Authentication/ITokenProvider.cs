using Agenda.Domain.Users;

namespace Agenda.Application.Abstractions.Authentication;

public interface ITokenProvider
{
    AccessToken Create(User user);
}

public sealed record AccessToken(string Value, DateTime ExpiresAtUtc);
