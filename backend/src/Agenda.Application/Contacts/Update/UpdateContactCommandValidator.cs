using Agenda.Application.Common;
using Agenda.Domain.Common;
using Agenda.Domain.Contacts;
using FluentValidation;

namespace Agenda.Application.Contacts.Update;

internal sealed class UpdateContactCommandValidator : AbstractValidator<UpdateContactCommand>
{
    public UpdateContactCommandValidator()
    {
        RuleFor(command => command.Name).MustBeValid(PersonName.Create);
        RuleFor(command => command.Email).MustBeValid(Email.Create);
        RuleFor(command => command.Phone).MustBeValid(PhoneNumber.Create);
    }
}
