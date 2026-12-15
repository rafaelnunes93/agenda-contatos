using Agenda.Application.Abstractions.Authentication;
using Agenda.Domain.Users;

namespace Agenda.Application.Users;

public sealed record AuthResponse(string AccessToken, DateTime ExpiresAt, UserResponse User)
{
    internal static AuthResponse From(User user, AccessToken token) =>
        new(token.Value, token.ExpiresAtUtc, new UserResponse(user.Id, user.Name.Value, user.Email.Value));
}

public sealed record UserResponse(Guid Id, string Name, string Email);
