using System.Text;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Agenda.Infrastructure.Messaging.RabbitMq;

internal sealed class RabbitMqEventBus(RabbitMqConnection connection, IOptions<RabbitMqOptions> options) : IEventBus
{
    private static readonly CreateChannelOptions ConfirmedPublishing = new(
        publisherConfirmationsEnabled: true,
        publisherConfirmationTrackingEnabled: true);

    public async Task PublishAsync(IntegrationMessage message, CancellationToken cancellationToken)
    {
        await using var channel = await connection.CreateChannelAsync(ConfirmedPublishing, cancellationToken);

        var properties = new BasicProperties
        {
            MessageId = message.Id.ToString(),
            Type = message.Name,
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent,
            Timestamp = new AmqpTimestamp(new DateTimeOffset(message.OccurredOnUtc).ToUnixTimeSeconds())
        };

        await channel.BasicPublishAsync(
            options.Value.Exchange,
            routingKey: message.Name,
            mandatory: false,
            properties,
            Encoding.UTF8.GetBytes(message.Payload),
            cancellationToken);
    }
}
