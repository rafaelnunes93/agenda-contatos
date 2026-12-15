namespace Agenda.Infrastructure.Messaging;

internal interface IEventBus
{
    Task PublishAsync(IntegrationMessage message, CancellationToken cancellationToken);
}

internal sealed record IntegrationMessage(Guid Id, string Name, string Payload, DateTime OccurredOnUtc);
