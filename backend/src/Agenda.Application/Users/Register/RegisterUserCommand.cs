using Agenda.Application.Abstractions.Messaging;

namespace Agenda.Application.Users.Register;

public sealed record RegisterUserCommand(string Name, string Email, string Password) : ICommand<AuthResponse>;
