using Agenda.Application.Abstractions.Messaging;

namespace Agenda.Application.Contacts.Delete;

public sealed record DeleteContactCommand(Guid Id) : ICommand;
