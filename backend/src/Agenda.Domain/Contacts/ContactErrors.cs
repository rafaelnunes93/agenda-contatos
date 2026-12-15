using Agenda.Domain.Abstractions;

namespace Agenda.Domain.Contacts;

public static class ContactErrors
{
    public static readonly Error NotFound = Error.NotFound("Contact.NotFound", "Contato não encontrado.");

    public static readonly Error EmailAlreadyInUse = Error.Conflict(
        "Contact.EmailAlreadyInUse", "Já existe um contato com este e-mail na sua agenda.");
}
