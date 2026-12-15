using Agenda.Application.Abstractions.Authentication;
using Agenda.Application.Abstractions.Data;
using Agenda.Application.Abstractions.Messaging;
using Agenda.Domain.Abstractions;
using Agenda.Domain.Contacts;

namespace Agenda.Application.Contacts.Delete;

internal sealed class DeleteContactCommandHandler(
    IContactRepository contacts,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider timeProvider)
    : ICommandHandler<DeleteContactCommand>
{
    public async Task<Result> Handle(DeleteContactCommand command, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(command.Id, currentUser.Id, cancellationToken);

        if (contact is null)
        {
            return ContactErrors.NotFound;
        }

        contact.Delete(timeProvider.GetUtcNow().UtcDateTime);
        contacts.Remove(contact);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
