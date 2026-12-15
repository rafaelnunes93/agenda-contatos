namespace Agenda.Application.Contacts;

public sealed record ContactResponse(
    Guid Id,
    string Name,
    string Email,
    string Phone,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
