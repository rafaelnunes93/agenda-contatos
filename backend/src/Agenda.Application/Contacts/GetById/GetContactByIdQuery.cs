using Agenda.Application.Abstractions.Messaging;

namespace Agenda.Application.Contacts.GetById;

public sealed record GetContactByIdQuery(Guid Id) : IQuery<ContactResponse>;
