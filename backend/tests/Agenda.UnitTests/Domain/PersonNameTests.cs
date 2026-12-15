using Agenda.Domain.Common;

namespace Agenda.UnitTests.Domain;

public class PersonNameTests
{
    [Theory]
    [InlineData("Ana", "Ana")]
    [InlineData("  João   da  Silva ", "João da Silva")]
    [InlineData("D'Ávila & Filhos 2", "D'Ávila & Filhos 2")]
    public void Create_ShouldCollapseWhitespace_WhenNameIsValid(string input, string expected)
    {
        var result = PersonName.Create(input);

        result.IsSuccess.Should().BeTrue();
        result.Value.Value.Should().Be(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Create_ShouldFail_WhenNameIsMissing(string? input)
    {
        PersonName.Create(input).Error.Should().Be(PersonName.Errors.Required);
    }

    [Fact]
    public void Create_ShouldFail_WhenNameIsTooShort()
    {
        PersonName.Create("A").Error.Should().Be(PersonName.Errors.InvalidLength);
    }

    [Fact]
    public void Create_ShouldFail_WhenNameIsTooLong()
    {
        var input = new string('a', PersonName.MaxLength + 1);

        PersonName.Create(input).Error.Should().Be(PersonName.Errors.InvalidLength);
    }

    [Theory]
    [InlineData("12345")]
    [InlineData("--")]
    public void Create_ShouldFail_WhenNameHasNoLetters(string input)
    {
        PersonName.Create(input).Error.Should().Be(PersonName.Errors.Invalid);
    }
}
