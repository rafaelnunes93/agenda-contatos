using Agenda.Infrastructure.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Agenda.UnitTests.Infrastructure;

public class JwtTokenProviderTests
{
    private static readonly JwtOptions Options = new()
    {
        Issuer = "agenda-api",
        Audience = "agenda-web",
        SecretKey = "unit-tests-secret-key-0123456789abcdef",
        ExpirationMinutes = 45
    };

    [Fact]
    public void Create_ShouldIssueTokenIdentifyingTheUser()
    {
        var user = Some.User();
        var provider = new JwtTokenProvider(
            Microsoft.Extensions.Options.Options.Create(Options),
            new FakeTimeProvider(new DateTimeOffset(Some.Moment)));

        var accessToken = provider.Create(user);

        var jwt = new JsonWebToken(accessToken.Value);
        jwt.Subject.Should().Be(user.Id.ToString());
        jwt.GetClaim(JwtRegisteredClaimNames.Email).Value.Should().Be(user.Email.Value);
        jwt.Issuer.Should().Be(Options.Issuer);
        jwt.Audiences.Should().ContainSingle().Which.Should().Be(Options.Audience);
        jwt.ValidTo.Should().Be(Some.Moment.AddMinutes(45));
        accessToken.ExpiresAtUtc.Should().Be(Some.Moment.AddMinutes(45));
    }
}
