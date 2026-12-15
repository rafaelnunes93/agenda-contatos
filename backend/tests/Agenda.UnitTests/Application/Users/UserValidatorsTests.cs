using Agenda.Application.Users.Login;
using Agenda.Application.Users.Register;

namespace Agenda.UnitTests.Application.Users;

public class UserValidatorsTests
{
    private static readonly RegisterUserCommand ValidRegistration = new("Rafael Teste", "rafael@exemplo.com", "Senha@123");

    [Fact]
    public void RegisterValidator_ShouldAccept_ValidCommand()
    {
        new RegisterUserCommandValidator().Validate(ValidRegistration).IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(null, "Informe a senha.")]
    [InlineData("", "Informe a senha.")]
    [InlineData("abc123", "A senha deve ter entre 8 e 128 caracteres.")]
    [InlineData("somenteletras", "A senha deve conter letras e números.")]
    [InlineData("1234567890", "A senha deve conter letras e números.")]
    public void RegisterValidator_ShouldRejectWeakPasswords(string? password, string expectedMessage)
    {
        var result = new RegisterUserCommandValidator().Validate(ValidRegistration with { Password = password! });

        result.Errors.Should().ContainSingle().Which.ErrorMessage.Should().Be(expectedMessage);
    }

    [Fact]
    public void RegisterValidator_ShouldValidateNameAndEmail()
    {
        var command = ValidRegistration with { Name = "R", Email = "rafael@" };

        var result = new RegisterUserCommandValidator().Validate(command);

        result.Errors.Select(failure => failure.PropertyName).Should().BeEquivalentTo("Name", "Email");
    }

    [Fact]
    public void LoginValidator_ShouldRequireEmailAndPassword()
    {
        var result = new LoginCommandValidator().Validate(new LoginCommand("", ""));

        result.Errors.Select(failure => failure.PropertyName).Should().BeEquivalentTo("Email", "Password");
    }
}
