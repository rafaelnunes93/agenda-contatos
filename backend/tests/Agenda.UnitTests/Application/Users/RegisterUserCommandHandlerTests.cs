using Agenda.Application.Abstractions.Authentication;
using Agenda.Application.Abstractions.Data;
using Agenda.Application.Users.Register;
using Agenda.Domain.Users;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace Agenda.UnitTests.Application.Users;

public class RegisterUserCommandHandlerTests
{
    private static readonly RegisterUserCommand Command = new("Rafael Teste", "Rafael@Exemplo.com", "Senha@123");
    private static readonly AccessToken Token = new("jwt", Some.Moment.AddHours(2));

    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly ITokenProvider _tokenProvider = Substitute.For<ITokenProvider>();
    private readonly RegisterUserCommandHandler _handler;

    public RegisterUserCommandHandlerTests()
    {
        _passwordHasher.Hash(Command.Password).Returns("hashed");
        _tokenProvider.Create(Arg.Any<User>()).Returns(Token);

        _handler = new RegisterUserCommandHandler(
            _users, _unitOfWork, _passwordHasher, _tokenProvider, new FakeTimeProvider(new DateTimeOffset(Some.Moment)));
    }

    [Fact]
    public async Task Handle_ShouldCreateAccountAndSignIn_WhenDataIsValid()
    {
        var result = await _handler.Handle(Command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.AccessToken.Should().Be(Token.Value);
        result.Value.ExpiresAt.Should().Be(Token.ExpiresAtUtc);
        result.Value.User.Email.Should().Be("rafael@exemplo.com");

        _users.Received(1).Add(Arg.Is<User>(user =>
            user.Id == result.Value.User.Id
            && user.PasswordHash == "hashed"
            && user.CreatedAtUtc == Some.Moment));

        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ShouldNeverStoreThePlainPassword()
    {
        await _handler.Handle(Command, CancellationToken.None);

        _users.DidNotReceive().Add(Arg.Is<User>(user => user.PasswordHash == Command.Password));
    }

    [Fact]
    public async Task Handle_ShouldFail_WhenEmailIsAlreadyRegistered()
    {
        _users.EmailExistsAsync(Some.Email("rafael@exemplo.com"), Arg.Any<CancellationToken>()).Returns(true);

        var result = await _handler.Handle(Command, CancellationToken.None);

        result.Error.Should().Be(UserErrors.EmailAlreadyRegistered);
        _users.DidNotReceive().Add(Arg.Any<User>());
    }
}
