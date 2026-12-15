using Agenda.Application.Common;
using Agenda.Application.Contacts.Create;
using Agenda.Application.Contacts.Search;
using Agenda.Application.Contacts.Update;
using Agenda.Domain.Common;
using Agenda.Domain.Contacts;

namespace Agenda.UnitTests.Application.Contacts;

public class ContactValidatorsTests
{
    [Fact]
    public void CreateValidator_ShouldAccept_ValidCommand()
    {
        var command = new CreateContactCommand("Marina Duarte", "marina@exemplo.com", "(11) 98888-7777");

        new CreateContactCommandValidator().Validate(command).IsValid.Should().BeTrue();
    }

    [Fact]
    public void CreateValidator_ShouldReportEveryInvalidField_WithDomainMessages()
    {
        var command = new CreateContactCommand("", "sem-arroba", "(10) 98888-7777");

        var result = new CreateContactCommandValidator().Validate(command);

        result.Errors.Select(failure => (failure.PropertyName, failure.ErrorCode, failure.ErrorMessage))
            .Should().BeEquivalentTo(
            [
                ("Name", PersonName.Errors.Required.Code, PersonName.Errors.Required.Message),
                ("Email", Email.Errors.Invalid.Code, Email.Errors.Invalid.Message),
                ("Phone", PhoneNumber.Errors.UnknownAreaCode.Code, PhoneNumber.Errors.UnknownAreaCode.Message)
            ]);
    }

    [Fact]
    public void CreateValidator_ShouldHandleMissingFields()
    {
        var command = new CreateContactCommand(null!, null!, null!);

        var result = new CreateContactCommandValidator().Validate(command);

        result.Errors.Select(failure => failure.PropertyName).Should().BeEquivalentTo("Name", "Email", "Phone");
    }

    [Fact]
    public void UpdateValidator_ShouldApplyTheSameRules()
    {
        var command = new UpdateContactCommand(Guid.NewGuid(), "M", "marina@exemplo.com", "11988887777");

        var result = new UpdateContactCommandValidator().Validate(command);

        result.Errors.Should().ContainSingle().Which.ErrorCode.Should().Be(PersonName.Errors.InvalidLength.Code);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, SearchContactsQueryValidator.MaxPageSize + 1)]
    public void SearchValidator_ShouldRejectInvalidPaging(int page, int pageSize)
    {
        var query = new SearchContactsQuery(null, page, pageSize, ContactSortField.Name, SortDirection.Asc);

        new SearchContactsQueryValidator().Validate(query).IsValid.Should().BeFalse();
    }

    [Fact]
    public void SearchValidator_ShouldRejectHugeSearchTermsAndUnknownSorting()
    {
        var query = new SearchContactsQuery(
            new string('a', SearchContactsQueryValidator.MaxSearchLength + 1),
            1,
            10,
            (ContactSortField)99,
            (SortDirection)99);

        var result = new SearchContactsQueryValidator().Validate(query);

        result.Errors.Select(failure => failure.PropertyName)
            .Should().BeEquivalentTo("Search", "SortBy", "SortDirection");
    }

    [Fact]
    public void SearchValidator_ShouldAccept_DefaultQuery()
    {
        var query = new SearchContactsQuery(null, 1, 10, ContactSortField.Name, SortDirection.Asc);

        new SearchContactsQueryValidator().Validate(query).IsValid.Should().BeTrue();
    }
}
