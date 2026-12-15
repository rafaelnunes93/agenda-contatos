using Agenda.Domain.Contacts;

namespace Agenda.UnitTests.Domain;

public class PhoneNumberTests
{
    [Theory]
    [InlineData("11987654321", "11987654321")]
    [InlineData("(11) 98765-4321", "11987654321")]
    [InlineData("+55 11 98765-4321", "11987654321")]
    [InlineData("5511987654321", "11987654321")]
    [InlineData("(31) 3245-6677", "3132456677")]
    [InlineData("+55 (31) 3245-6677", "3132456677")]
    [InlineData("(55) 99876-5432", "55998765432")]
    [InlineData("(55) 3221-4455", "5532214455")]
    public void Create_ShouldKeepOnlyNationalDigits_WhenPhoneIsValid(string input, string expected)
    {
        var result = PhoneNumber.Create(input);

        result.IsSuccess.Should().BeTrue();
        result.Value.Value.Should().Be(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_ShouldFail_WhenPhoneIsMissing(string? input)
    {
        PhoneNumber.Create(input).Error.Should().Be(PhoneNumber.Errors.Required);
    }

    [Theory]
    [InlineData("98765-4321")]
    [InlineData("119876543")]
    [InlineData("119876543210")]
    [InlineData("telefone")]
    [InlineData("(11) 88765-4321")]
    [InlineData("(11) 9245-6677")]
    [InlineData("(11) 1245-6677")]
    public void Create_ShouldFail_WhenNumberIsInvalid(string input)
    {
        PhoneNumber.Create(input).Error.Should().Be(PhoneNumber.Errors.Invalid);
    }

    [Theory]
    [InlineData("(10) 98765-4321")]
    [InlineData("(23) 98765-4321")]
    [InlineData("(00) 3245-6677")]
    public void Create_ShouldFail_WhenAreaCodeDoesNotExist(string input)
    {
        PhoneNumber.Create(input).Error.Should().Be(PhoneNumber.Errors.UnknownAreaCode);
    }
}
