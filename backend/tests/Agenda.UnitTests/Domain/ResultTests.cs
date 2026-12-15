using Agenda.Domain.Abstractions;

namespace Agenda.UnitTests.Domain;

public class ResultTests
{
    private static readonly Error SomeError = Error.Validation("Some.Error", "Algo deu errado.");

    [Fact]
    public void Value_ShouldThrow_WhenResultIsFailure()
    {
        Result<int> result = SomeError;

        var act = () => result.Value;

        result.IsFailure.Should().BeTrue();
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Error_ShouldThrow_WhenResultIsSuccess()
    {
        Result<int> result = 42;

        var act = () => result.Error;

        result.Value.Should().Be(42);
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void FirstErrorOf_ShouldReturnFirstFailure()
    {
        var other = Error.Conflict("Other.Error", "Outro erro.");

        Result.FirstErrorOf(Result.Success(), Result.Failure(SomeError), Result.Failure(other))
            .Should().Be(SomeError);
    }

    [Fact]
    public void FirstErrorOf_ShouldReturnNull_WhenEverythingSucceeded()
    {
        Result.FirstErrorOf(Result.Success(), Result.Success(1)).Should().BeNull();
    }
}
