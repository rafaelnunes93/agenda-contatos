using Agenda.Application.Abstractions.Authentication;
using Agenda.Application.Abstractions.Data;
using Agenda.Application.Abstractions.Messaging;
using Agenda.Domain.Abstractions;
using Agenda.Domain.Common;
using Agenda.Domain.Contacts;

namespace Agenda.Application.Contacts.Create;

internal sealed class CreateContactCommandHandler(
    IContactRepository contacts,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider timeProvider)
    : ICommandHandler<CreateContactCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateContactCommand command, CancellationToken cancellationToken)
    {
        var name = PersonName.Create(command.Name);
        var email = Email.Create(command.Email);
        var phone = PhoneNumber.Create(command.Phone);

        if (Result.FirstErrorOf(name, email, phone) is { } error)
        {
            return error;
        }

        var ownerId = currentUser.Id;

        if (await contacts.EmailInUseAsync(ownerId, email.Value, ignoredContactId: null, cancellationToken))
        {
            return ContactErrors.EmailAlreadyInUse;
        }

        var contact = Contact.Create(
            ownerId, name.Value, email.Value, phone.Value, timeProvider.GetUtcNow().UtcDateTime);

        contacts.Add(contact);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return contact.Id;
    }
}
