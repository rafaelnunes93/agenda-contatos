using Agenda.Application.Abstractions.Authentication;
using Agenda.Application.Abstractions.Data;
using Agenda.Application.Abstractions.Messaging;
using Agenda.Domain.Abstractions;
using Agenda.Domain.Common;
using Agenda.Domain.Contacts;

namespace Agenda.Application.Contacts.Update;

internal sealed class UpdateContactCommandHandler(
    IContactRepository contacts,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider timeProvider)
    : ICommandHandler<UpdateContactCommand>
{
    public async Task<Result> Handle(UpdateContactCommand command, CancellationToken cancellationToken)
    {
        var name = PersonName.Create(command.Name);
        var email = Email.Create(command.Email);
        var phone = PhoneNumber.Create(command.Phone);

        if (Result.FirstErrorOf(name, email, phone) is { } error)
        {
            return error;
        }

        var ownerId = currentUser.Id;
        var contact = await contacts.GetByIdAsync(command.Id, ownerId, cancellationToken);

        if (contact is null)
        {
            return ContactErrors.NotFound;
        }

        if (await contacts.EmailInUseAsync(ownerId, email.Value, contact.Id, cancellationToken))
        {
            return ContactErrors.EmailAlreadyInUse;
        }

        contact.Update(name.Value, email.Value, phone.Value, timeProvider.GetUtcNow().UtcDateTime);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
