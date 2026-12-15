using Agenda.Application.Abstractions.Authentication;
using Agenda.Application.Abstractions.Data;
using Agenda.Application.Contacts.Update;
using Agenda.Domain.Common;
using Agenda.Domain.Contacts;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace Agenda.UnitTests.Application.Contacts;

public class UpdateContactCommandHandlerTests
{
    private static readonly Guid OwnerId = Guid.NewGuid();

    private readonly IContactRepository _contacts = Substitute.For<IContactRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
    private readonly FakeTimeProvider _timeProvider = new(new DateTimeOffset(Some.Moment.AddDays(1)));
    private readonly UpdateContactCommandHandler _handler;

    public UpdateContactCommandHandlerTests()
    {
        _currentUser.Id.Returns(OwnerId);
        _handler = new UpdateContactCommandHandler(_contacts, _unitOfWork, _currentUser, _timeProvider);
    }

    [Fact]
    public async Task Handle_ShouldUpdateContact_WhenDataIsValid()
    {
        var contact = GivenExistingContact();
        var command = new UpdateContactCommand(contact.Id, "Marina D. Lima", "marina.lima@exemplo.com", "(21) 3344-5566");

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        contact.Name.Value.Should().Be("Marina D. Lima");
        contact.Email.Value.Should().Be("marina.lima@exemplo.com");
        contact.Phone.Value.Should().Be("2133445566");
        contact.UpdatedAtUtc.Should().Be(Some.Moment.AddDays(1));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ShouldFail_WhenContactIsNotInTheUsersAgenda()
    {
        var command = new UpdateContactCommand(Guid.NewGuid(), "Marina Duarte", "marina@exemplo.com", "11988887777");

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Error.Should().Be(ContactErrors.NotFound);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ShouldFail_WhenEmailBelongsToAnotherContact()
    {
        var contact = GivenExistingContact();
        var takenEmail = Some.Email("outro@exemplo.com");

        _contacts.EmailInUseAsync(OwnerId, takenEmail, contact.Id, Arg.Any<CancellationToken>()).Returns(true);

        var command = new UpdateContactCommand(contact.Id, "Marina Duarte", takenEmail.Value, "11988887777");

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Error.Should().Be(ContactErrors.EmailAlreadyInUse);
        contact.Email.Should().NotBe(takenEmail);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ShouldFail_WhenDataBreaksDomainRules()
    {
        var contact = GivenExistingContact();
        var command = new UpdateContactCommand(contact.Id, "Marina Duarte", "sem-arroba", "11988887777");

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Error.Should().Be(Email.Errors.Invalid);
    }

    private Contact GivenExistingContact()
    {
        var contact = Some.Contact(OwnerId);

        _contacts.GetByIdAsync(contact.Id, OwnerId, Arg.Any<CancellationToken>()).Returns(contact);

        return contact;
    }
}
