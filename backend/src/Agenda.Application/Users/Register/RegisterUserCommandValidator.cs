using Agenda.Application.Common;
using Agenda.Domain.Common;
using FluentValidation;

namespace Agenda.Application.Users.Register;

internal sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public const int MinPasswordLength = 8;
    public const int MaxPasswordLength = 128;

    public RegisterUserCommandValidator()
    {
        RuleFor(command => command.Name).MustBeValid(PersonName.Create);
        RuleFor(command => command.Email).MustBeValid(Email.Create);

        RuleFor(command => command.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Informe a senha.")
            .Length(MinPasswordLength, MaxPasswordLength)
            .WithMessage($"A senha deve ter entre {MinPasswordLength} e {MaxPasswordLength} caracteres.")
            .Must(password => password.Any(char.IsLetter) && password.Any(char.IsDigit))
            .WithMessage("A senha deve conter letras e números.");
    }
}
