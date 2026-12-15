using Agenda.Application.Behaviors;
using Agenda.Application.Contacts.Create;
using Agenda.Domain.Abstractions;
using FluentValidation;

namespace Agenda.UnitTests.Application;

public class ValidationBehaviorTests
{
    private readonly ValidationBehavior<CreateContactCommand, Result<Guid>> _behavior =
        new([new CreateContactCommandValidator()]);

    [Fact]
    public async Task Handle_ShouldCallTheHandler_WhenRequestIsValid()
    {
        var contactId = Guid.NewGuid();
        var command = new CreateContactCommand("Marina Duarte", "marina@exemplo.com", "11988887777");

        var result = await _behavior.Handle(command, () => Task.FromResult<Result<Guid>>(contactId), CancellationToken.None);

        result.Value.Should().Be(contactId);
    }

    [Fact]
    public async Task Handle_ShouldShortCircuit_WhenRequestIsInvalid()
    {
        var handlerWasCalled = false;
        var command = new CreateContactCommand("Marina Duarte", "marina@", "11988887777");

        var act = () => _behavior.Handle(
            command,
            () =>
            {
                handlerWasCalled = true;
                return Task.FromResult<Result<Guid>>(Guid.NewGuid());
            },
            CancellationToken.None);

        var exception = await act.Should().ThrowAsync<ValidationException>();
        exception.Which.Errors.Should().ContainSingle().Which.PropertyName.Should().Be("Email");
        handlerWasCalled.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ShouldCallTheHandler_WhenThereAreNoValidators()
    {
        var behavior = new ValidationBehavior<CreateContactCommand, Result<Guid>>([]);
        var command = new CreateContactCommand("", "", "");

        var result = await behavior.Handle(
            command, () => Task.FromResult<Result<Guid>>(Guid.Empty), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
    }
}
