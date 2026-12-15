using Agenda.Application.Abstractions.Messaging;

namespace Agenda.Application.Contacts.Create;

public sealed record CreateContactCommand(string Name, string Email, string Phone) : ICommand<Guid>;
