using System.Diagnostics;
using Agenda.Domain.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Agenda.Application.Behaviors;

internal sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : Result
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var startedAt = Stopwatch.GetTimestamp();

        var response = await next();

        var elapsedMs = Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds;

        if (response.IsFailure)
        {
            logger.LogWarning(
                "{Request} failed with {ErrorCode} after {ElapsedMs:0.0} ms",
                requestName, response.Error.Code, elapsedMs);
        }
        else
        {
            logger.LogInformation("{Request} handled in {ElapsedMs:0.0} ms", requestName, elapsedMs);
        }

        return response;
    }
}
