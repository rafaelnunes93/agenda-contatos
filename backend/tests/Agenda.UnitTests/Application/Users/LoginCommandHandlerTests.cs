using Agenda.Application.Abstractions.Authentication;
using Agenda.Application.Users.Login;
using Agenda.Domain.Users;
using NSubstitute;

namespace Agenda.UnitTests.Application.Users;

public class LoginCommandHandlerTests
{
    private static readonly User Rafael = Some.User("rafael@exemplo.com", passwordHash: "hashed");
    private static readonly AccessToken Token = new("jwt", Some.Moment.AddHours(2));

    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly ITokenProvider _tokenProvider = Substitute.For<ITokenProvider>();
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _users.GetByEmailAsync(Rafael.Email, Arg.Any<CancellationToken>()).Returns(Rafael);
        _passwordHasher.Verify("Senha@123", "hashed").Returns(true);
        _tokenProvider.Create(Rafael).Returns(Token);

        _handler = new LoginCommandHandler(_users, _passwordHasher, _tokenProvider);
    }

    [Fact]
    public async Task Handle_ShouldReturnToken_WhenCredentialsMatch()
    {
        var result = await _handler.Handle(new LoginCommand("RAFAEL@exemplo.com", "Senha@123"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.AccessToken.Should().Be(Token.Value);
        result.Value.User.Id.Should().Be(Rafael.Id);
    }

    [Theory]
    [InlineData("rafael@exemplo.com", "senha-errada")]
    [InlineData("ninguem@exemplo.com", "Senha@123")]
    [InlineData("nem-e-email", "Senha@123")]
    public async Task Handle_ShouldFailWithTheSameError_WhenEmailOrPasswordIsWrong(string email, string password)
    {
        var result = await _handler.Handle(new LoginCommand(email, password), CancellationToken.None);

        result.Error.Should().Be(UserErrors.InvalidCredentials);
        _tokenProvider.DidNotReceive().Create(Arg.Any<User>());
    }
}
