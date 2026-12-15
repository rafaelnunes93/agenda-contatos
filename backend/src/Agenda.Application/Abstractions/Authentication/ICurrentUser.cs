namespace Agenda.Application.Abstractions.Authentication;

public interface ICurrentUser
{
    Guid Id { get; }
}
