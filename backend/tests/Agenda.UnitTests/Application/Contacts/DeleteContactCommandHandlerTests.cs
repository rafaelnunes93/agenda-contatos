using Agenda.Application.Abstractions.Authentication;
using Agenda.Application.Abstractions.Data;
using Agenda.Application.Contacts.Delete;
using Agenda.Domain.Contacts;
using Agenda.Domain.Contacts.Events;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace Agenda.UnitTests.Application.Contacts;

public class DeleteContactCommandHandlerTests
{
    private static readonly Guid OwnerId = Guid.NewGuid();

    private readonly IContactRepository _contacts = Substitute.For<IContactRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
    private readonly DeleteContactCommandHandler _handler;

    public DeleteContactCommandHandlerTests()
    {
        _currentUser.Id.Returns(OwnerId);
        _handler = new DeleteContactCommandHandler(_contacts, _unitOfWork, _currentUser, new FakeTimeProvider());
    }

    [Fact]
    public async Task Handle_ShouldRemoveContact_WhenItExists()
    {
        var contact = Some.Contact(OwnerId);
        _contacts.GetByIdAsync(contact.Id, OwnerId, Arg.Any<CancellationToken>()).Returns(contact);

        var result = await _handler.Handle(new DeleteContactCommand(contact.Id), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        contact.DomainEvents.Should().ContainSingle(domainEvent => domainEvent is ContactDeleted);
        _contacts.Received(1).Remove(contact);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ShouldFail_WhenContactIsNotInTheUsersAgenda()
    {
        var result = await _handler.Handle(new DeleteContactCommand(Guid.NewGuid()), CancellationToken.None);

        result.Error.Should().Be(ContactErrors.NotFound);
        _contacts.DidNotReceive().Remove(Arg.Any<Contact>());
    }
}
