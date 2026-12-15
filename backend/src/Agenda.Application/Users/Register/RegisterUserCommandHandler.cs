using Agenda.Application.Abstractions.Authentication;
using Agenda.Application.Abstractions.Data;
using Agenda.Application.Abstractions.Messaging;
using Agenda.Domain.Abstractions;
using Agenda.Domain.Common;
using Agenda.Domain.Users;

namespace Agenda.Application.Users.Register;

internal sealed class RegisterUserCommandHandler(
    IUserRepository users,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    ITokenProvider tokenProvider,
    TimeProvider timeProvider)
    : ICommandHandler<RegisterUserCommand, AuthResponse>
{
    public async Task<Result<AuthResponse>> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        var name = PersonName.Create(command.Name);
        var email = Email.Create(command.Email);

        if (Result.FirstErrorOf(name, email) is { } error)
        {
            return error;
        }

        if (await users.EmailExistsAsync(email.Value, cancellationToken))
        {
            return UserErrors.EmailAlreadyRegistered;
        }

        var user = User.Register(
            name.Value,
            email.Value,
            passwordHasher.Hash(command.Password),
            timeProvider.GetUtcNow().UtcDateTime);

        users.Add(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return AuthResponse.From(user, tokenProvider.Create(user));
    }
}
