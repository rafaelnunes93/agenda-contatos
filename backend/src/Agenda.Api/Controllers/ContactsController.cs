using Agenda.Api.Contracts;
using Agenda.Application.Common;
using Agenda.Application.Contacts;
using Agenda.Application.Contacts.Create;
using Agenda.Application.Contacts.Delete;
using Agenda.Application.Contacts.GetById;
using Agenda.Application.Contacts.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.Api.Controllers;

[Authorize]
[Route("api/v1/contacts")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public sealed class ContactsController(ISender sender) : ApiController(sender)
{
    /// <summary>Lista os contatos da agenda do usuário, com busca, ordenação e paginação.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResult<ContactResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Search([FromQuery] SearchContactsRequest request, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(request.ToQuery(), cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : Failure(result.Error);
    }

    /// <summary>Busca um contato pelo identificador.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<ContactResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(new GetContactByIdQuery(id), cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : Failure(result.Error);
    }

    /// <summary>Adiciona um contato à agenda.</summary>
    [HttpPost]
    [ProducesResponseType<CreatedResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(SaveContactRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateContactCommand(request.Name, request.Email, request.Phone);
        var result = await Sender.Send(command, cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value }, new CreatedResponse(result.Value))
            : Failure(result.Error);
    }

    /// <summary>Atualiza os dados de um contato.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, SaveContactRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateContactCommand(id, request.Name, request.Email, request.Phone);
        var result = await Sender.Send(command, cancellationToken);

        return result.IsSuccess ? NoContent() : Failure(result.Error);
    }

    /// <summary>Remove um contato da agenda.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(new DeleteContactCommand(id), cancellationToken);

        return result.IsSuccess ? NoContent() : Failure(result.Error);
    }
}
