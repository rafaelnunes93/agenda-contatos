using Agenda.Infrastructure.Authentication;

namespace Agenda.UnitTests.Infrastructure;

public class Pbkdf2PasswordHasherTests
{
    private const string Password = "Senha@123";

    private readonly Pbkdf2PasswordHasher _hasher = new();

    [Fact]
    public void Verify_ShouldSucceed_WhenPasswordMatchesTheHash()
    {
        var hash = _hasher.Hash(Password);

        _hasher.Verify(Password, hash).Should().BeTrue();
    }

    [Fact]
    public void Verify_ShouldFail_WhenPasswordIsDifferent()
    {
        var hash = _hasher.Hash(Password);

        _hasher.Verify("senha@123", hash).Should().BeFalse();
    }

    [Fact]
    public void Hash_ShouldUseARandomSalt()
    {
        var first = _hasher.Hash(Password);
        var second = _hasher.Hash(Password);

        first.Should().NotBe(second).And.NotContain(Password);
    }

    [Theory]
    [InlineData("")]
    [InlineData("texto-qualquer")]
    [InlineData("210000.nao-e-base64.nao-e-base64")]
    [InlineData("abc.AAAAAAAAAAAAAAAAAAAAAA==.AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=")]
    public void Verify_ShouldFail_WhenHashIsMalformed(string malformedHash)
    {
        _hasher.Verify(Password, malformedHash).Should().BeFalse();
    }
}
