using Microsoft.Extensions.Logging;

namespace Agenda.Infrastructure.Messaging;

internal sealed class LogOnlyEventBus(ILogger<LogOnlyEventBus> logger) : IEventBus
{
    public Task PublishAsync(IntegrationMessage message, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Broker disabled, event {EventName} ({MessageId}) was not published",
            message.Name, message.Id);

        return Task.CompletedTask;
    }
}
