using Agenda.Application.Abstractions.Authentication;
using Agenda.Application.Abstractions.Messaging;
using Agenda.Domain.Abstractions;
using Agenda.Domain.Common;
using Agenda.Domain.Users;

namespace Agenda.Application.Users.Login;

internal sealed class LoginCommandHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    ITokenProvider tokenProvider)
    : ICommandHandler<LoginCommand, AuthResponse>
{
    public async Task<Result<AuthResponse>> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var email = Email.Create(command.Email);

        if (email.IsFailure)
        {
            return UserErrors.InvalidCredentials;
        }

        var user = await users.GetByEmailAsync(email.Value, cancellationToken);

        if (user is null || !passwordHasher.Verify(command.Password, user.PasswordHash))
        {
            return UserErrors.InvalidCredentials;
        }

        return AuthResponse.From(user, tokenProvider.Create(user));
    }
}
