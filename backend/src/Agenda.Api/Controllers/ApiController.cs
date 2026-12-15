using System.Net.Mime;
using Agenda.Domain.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.Api.Controllers;

[ApiController]
[Produces(MediaTypeNames.Application.Json)]
public abstract class ApiController(ISender sender) : ControllerBase
{
    protected ISender Sender { get; } = sender;

    protected ObjectResult Failure(Error error)
    {
        var (statusCode, title) = error.Type switch
        {
            ErrorType.NotFound => (StatusCodes.Status404NotFound, "Recurso não encontrado"),
            ErrorType.Conflict => (StatusCodes.Status409Conflict, "Conflito"),
            ErrorType.Unauthorized => (StatusCodes.Status401Unauthorized, "Não autorizado"),
            _ => (StatusCodes.Status400BadRequest, "Requisição inválida")
        };

        return Problem(
            detail: error.Message,
            statusCode: statusCode,
            title: title,
            extensions: new Dictionary<string, object?> { ["code"] = error.Code });
    }
}
