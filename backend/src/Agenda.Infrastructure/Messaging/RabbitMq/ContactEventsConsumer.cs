using System.Text;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Agenda.Infrastructure.Messaging.RabbitMq;

internal sealed class ContactEventsConsumer(
    RabbitMqConnection connection,
    IOptions<RabbitMqOptions> options,
    ILogger<ContactEventsConsumer> logger)
    : BackgroundService
{
    private const string Queue = "agenda.contact-activity";
    private const string BindingKey = "contact.*";
    private const ushort PrefetchCount = 10;

    private static readonly TimeSpan ReconnectDelay = TimeSpan.FromSeconds(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumeAsync(stoppingToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogWarning(exception, "Broker unavailable, retrying in {Delay}", ReconnectDelay);
                await Task.Delay(ReconnectDelay, stoppingToken);
            }
        }
    }

    private async Task ConsumeAsync(CancellationToken stoppingToken)
    {
        await using var channel = await connection.CreateChannelAsync(channelOptions: null, stoppingToken);

        await channel.QueueDeclareAsync(
            Queue, durable: true, exclusive: false, autoDelete: false, cancellationToken: stoppingToken);
        await channel.QueueBindAsync(Queue, options.Value.Exchange, BindingKey, cancellationToken: stoppingToken);
        await channel.BasicQosAsync(prefetchSize: 0, PrefetchCount, global: false, stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, delivery) =>
        {
            logger.LogInformation(
                "Received {EventName} ({MessageId}): {Payload}",
                delivery.RoutingKey,
                delivery.BasicProperties.MessageId,
                Encoding.UTF8.GetString(delivery.Body.Span));

            await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, stoppingToken);
        };

        await channel.BasicConsumeAsync(Queue, autoAck: false, consumer, stoppingToken);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
