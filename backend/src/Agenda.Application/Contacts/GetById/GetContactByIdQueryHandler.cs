using Agenda.Application.Abstractions.Authentication;
using Agenda.Application.Abstractions.Messaging;
using Agenda.Domain.Abstractions;
using Agenda.Domain.Contacts;

namespace Agenda.Application.Contacts.GetById;

internal sealed class GetContactByIdQueryHandler(IContactQueries queries, ICurrentUser currentUser)
    : IQueryHandler<GetContactByIdQuery, ContactResponse>
{
    public async Task<Result<ContactResponse>> Handle(GetContactByIdQuery query, CancellationToken cancellationToken)
    {
        var contact = await queries.GetByIdAsync(query.Id, currentUser.Id, cancellationToken);

        return contact is null ? ContactErrors.NotFound : contact;
    }
}
