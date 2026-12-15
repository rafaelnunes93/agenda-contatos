using Agenda.Application.Abstractions.Messaging;

namespace Agenda.Application.Contacts.Update;

public sealed record UpdateContactCommand(Guid Id, string Name, string Email, string Phone) : ICommand;
