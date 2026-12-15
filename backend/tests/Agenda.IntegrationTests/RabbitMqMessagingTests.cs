using System.Text;
using Agenda.Infrastructure.Messaging;
using Agenda.Infrastructure.Messaging.RabbitMq;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using Testcontainers.RabbitMq;

namespace Agenda.IntegrationTests;

public class RabbitMqMessagingTests : IAsyncLifetime
{
    private const string ConsumerQueue = "agenda.contact-activity";

    private readonly RabbitMqContainer _rabbitMq = new RabbitMqBuilder("rabbitmq:4-management-alpine")
        .WithUsername("agenda")
        .WithPassword("agenda")
        .Build();

    private IOptions<RabbitMqOptions> _options = null!;
    private RabbitMqConnection _connection = null!;

    public async Task InitializeAsync()
    {
        await _rabbitMq.StartAsync();

        _options = Options.Create(new RabbitMqOptions
        {
            Enabled = true,
            Host = _rabbitMq.Hostname,
            Port = _rabbitMq.GetMappedPublicPort(5672),
            Username = "agenda",
            Password = "agenda"
        });

        _connection = new RabbitMqConnection(_options);
    }

    public async Task DisposeAsync()
    {
        await _connection.DisposeAsync();
        await _rabbitMq.DisposeAsync();
    }

    [Fact]
    public async Task Publish_ShouldRouteAPersistentMessageByEventName()
    {
        var message = NewMessage("contact.updated");
        await using var channel = await _connection.CreateChannelAsync(channelOptions: null, CancellationToken.None);
        var queue = await channel.QueueDeclareAsync();
        await channel.QueueBindAsync(queue.QueueName, _options.Value.Exchange, "contact.*");

        await new RabbitMqEventBus(_connection, _options).PublishAsync(message, CancellationToken.None);

        var delivered = await channel.BasicGetAsync(queue.QueueName, autoAck: true);
        delivered.Should().NotBeNull();
        delivered!.RoutingKey.Should().Be("contact.updated");
        delivered.BasicProperties.MessageId.Should().Be(message.Id.ToString());
        delivered.BasicProperties.DeliveryMode.Should().Be(DeliveryModes.Persistent);
        Encoding.UTF8.GetString(delivered.Body.Span).Should().Be(message.Payload);
    }

    [Fact]
    public async Task Consumer_ShouldTakeContactEventsFromItsQueue()
    {
        await using var channel = await _connection.CreateChannelAsync(channelOptions: null, CancellationToken.None);
        await channel.QueueDeclareAsync(ConsumerQueue, durable: true, exclusive: false, autoDelete: false);
        await channel.QueueBindAsync(ConsumerQueue, _options.Value.Exchange, "contact.*");

        await new RabbitMqEventBus(_connection, _options).PublishAsync(NewMessage("contact.created"), CancellationToken.None);
        (await PendingMessagesAsync(channel)).Should().Be(1);

        using var consumer = new ContactEventsConsumer(_connection, _options, NullLogger<ContactEventsConsumer>.Instance);
        await consumer.StartAsync(CancellationToken.None);

        var deadline = DateTime.UtcNow.AddSeconds(10);

        while (await PendingMessagesAsync(channel) > 0 && DateTime.UtcNow < deadline)
        {
            await Task.Delay(100);
        }

        await consumer.StopAsync(CancellationToken.None);

        (await PendingMessagesAsync(channel)).Should().Be(0);
    }

    private static IntegrationMessage NewMessage(string name) =>
        new(Guid.NewGuid(), name, $$"""{"contactId":"{{Guid.NewGuid()}}"}""", DateTime.UtcNow);

    private static async Task<uint> PendingMessagesAsync(IChannel channel) =>
        (await channel.QueueDeclarePassiveAsync(ConsumerQueue)).MessageCount;
}
