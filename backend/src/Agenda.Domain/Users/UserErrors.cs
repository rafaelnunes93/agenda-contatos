using Agenda.Domain.Abstractions;

namespace Agenda.Domain.Users;

public static class UserErrors
{
    public static readonly Error EmailAlreadyRegistered = Error.Conflict(
        "User.EmailAlreadyRegistered", "Já existe uma conta com este e-mail.");

    public static readonly Error InvalidCredentials = Error.Unauthorized(
        "User.InvalidCredentials", "E-mail ou senha inválidos.");
}
