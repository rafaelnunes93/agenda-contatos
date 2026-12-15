using Agenda.Application.Abstractions.Authentication;
using Agenda.Application.Abstractions.Data;
using Agenda.Application.Contacts.Create;
using Agenda.Domain.Common;
using Agenda.Domain.Contacts;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace Agenda.UnitTests.Application.Contacts;

public class CreateContactCommandHandlerTests
{
    private static readonly Guid OwnerId = Guid.NewGuid();
    private static readonly CreateContactCommand Command = new("Marina Duarte", "Marina@Exemplo.com", "(11) 98888-7777");

    private readonly IContactRepository _contacts = Substitute.For<IContactRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
    private readonly FakeTimeProvider _timeProvider = new(new DateTimeOffset(Some.Moment));
    private readonly CreateContactCommandHandler _handler;

    public CreateContactCommandHandlerTests()
    {
        _currentUser.Id.Returns(OwnerId);
        _handler = new CreateContactCommandHandler(_contacts, _unitOfWork, _currentUser, _timeProvider);
    }

    [Fact]
    public async Task Handle_ShouldSaveContactInTheUsersAgenda_WhenDataIsValid()
    {
        var result = await _handler.Handle(Command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();

        _contacts.Received(1).Add(Arg.Is<Contact>(contact =>
            contact.Id == result.Value
            && contact.OwnerId == OwnerId
            && contact.Name.Value == "Marina Duarte"
            && contact.Email.Value == "marina@exemplo.com"
            && contact.Phone.Value == "11988887777"
            && contact.CreatedAtUtc == Some.Moment));

        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ShouldFail_WhenEmailIsAlreadyInTheAgenda()
    {
        _contacts.EmailInUseAsync(OwnerId, Some.Email(), null, Arg.Any<CancellationToken>()).Returns(true);

        var result = await _handler.Handle(Command, CancellationToken.None);

        result.Error.Should().Be(ContactErrors.EmailAlreadyInUse);
        _contacts.DidNotReceive().Add(Arg.Any<Contact>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ShouldFail_WhenDataBreaksDomainRules()
    {
        var result = await _handler.Handle(Command with { Phone = "1234" }, CancellationToken.None);

        result.Error.Should().Be(PhoneNumber.Errors.Invalid);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ShouldReportTheFirstBrokenRule()
    {
        var command = new CreateContactCommand("", "invalido", "1234");

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Error.Should().Be(PersonName.Errors.Required);
    }
}
