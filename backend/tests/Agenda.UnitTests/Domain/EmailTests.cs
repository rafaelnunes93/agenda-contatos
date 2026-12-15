using Agenda.Domain.Common;

namespace Agenda.UnitTests.Domain;

public class EmailTests
{
    [Theory]
    [InlineData("ana@exemplo.com", "ana@exemplo.com")]
    [InlineData("  Ana.Souza@Exemplo.COM.BR ", "ana.souza@exemplo.com.br")]
    [InlineData("ana+agenda@sub.exemplo.io", "ana+agenda@sub.exemplo.io")]
    public void Create_ShouldNormalize_WhenEmailIsValid(string input, string expected)
    {
        var result = Email.Create(input);

        result.IsSuccess.Should().BeTrue();
        result.Value.Value.Should().Be(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_ShouldFail_WhenEmailIsMissing(string? input)
    {
        Email.Create(input).Error.Should().Be(Email.Errors.Required);
    }

    [Theory]
    [InlineData("ana")]
    [InlineData("ana@")]
    [InlineData("@exemplo.com")]
    [InlineData("ana@exemplo")]
    [InlineData("ana@@exemplo.com")]
    [InlineData("ana souza@exemplo.com")]
    [InlineData("ana..souza@exemplo.com")]
    [InlineData(".ana@exemplo.com")]
    [InlineData("ana@-exemplo.com")]
    [InlineData("ana@exemplo.c")]
    public void Create_ShouldFail_WhenFormatIsInvalid(string input)
    {
        Email.Create(input).Error.Should().Be(Email.Errors.Invalid);
    }

    [Fact]
    public void Create_ShouldFail_WhenEmailExceedsMaxLength()
    {
        var input = new string('a', Email.MaxLength) + "@exemplo.com";

        Email.Create(input).Error.Should().Be(Email.Errors.TooLong);
    }

    [Fact]
    public void Emails_ShouldBeEqual_WhenTheyDifferOnlyByCase()
    {
        Email.Create("Ana@Exemplo.com").Value.Should().Be(Email.Create("ana@exemplo.com").Value);
    }
}
