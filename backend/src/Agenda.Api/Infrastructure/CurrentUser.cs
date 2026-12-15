using System.Security.Claims;
using Agenda.Application.Abstractions.Authentication;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Agenda.Api.Infrastructure;

internal sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Guid Id =>
        Guid.TryParse(httpContextAccessor.HttpContext?.User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id)
            ? id
            : throw new InvalidOperationException("There is no authenticated user in the current context.");
}
