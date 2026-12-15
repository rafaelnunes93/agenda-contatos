using Agenda.Application.Abstractions.Messaging;

namespace Agenda.Application.Users.Login;

public sealed record LoginCommand(string Email, string Password) : ICommand<AuthResponse>;
