using FluentValidation;

namespace Agenda.Application.Users.Login;

internal sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(command => command.Email).NotEmpty().WithMessage("Informe o e-mail.");
        RuleFor(command => command.Password).NotEmpty().WithMessage("Informe a senha.");
    }
}
