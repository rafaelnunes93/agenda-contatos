using System.Collections.Concurrent;
using Agenda.Infrastructure.Messaging;

namespace Agenda.IntegrationTests.Infrastructure;

internal sealed class RecordingEventBus : IEventBus
{
    private readonly ConcurrentQueue<IntegrationMessage> _published = new();
    private int _failuresLeft;

    public IReadOnlyCollection<IntegrationMessage> Published => _published;

    public void FailNextPublish() => Interlocked.Exchange(ref _failuresLeft, 1);

    public Task PublishAsync(IntegrationMessage message, CancellationToken cancellationToken)
    {
        if (Interlocked.Exchange(ref _failuresLeft, 0) > 0)
        {
            throw new InvalidOperationException("Broker is down.");
        }

        _published.Enqueue(message);

        return Task.CompletedTask;
    }
}
