using Agenda.Infrastructure.Messaging;
using Agenda.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Agenda.Infrastructure.Outbox;

internal sealed class OutboxPublisher(
    AgendaDbContext dbContext,
    IEventBus eventBus,
    IOptions<OutboxOptions> options,
    TimeProvider timeProvider)
{
    public async Task<int> PublishPendingAsync(CancellationToken cancellationToken)
    {
        var batchSize = options.Value.BatchSize;

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var messages = await dbContext.OutboxMessages
            .FromSql($"""
                SELECT id, name, payload, occurred_on, processed_on
                FROM outbox_messages
                WHERE processed_on IS NULL
                ORDER BY occurred_on
                LIMIT {batchSize}
                FOR UPDATE SKIP LOCKED
                """)
            .ToListAsync(cancellationToken);

        try
        {
            foreach (var message in messages)
            {
                await eventBus.PublishAsync(
                    new IntegrationMessage(message.Id, message.Name, message.Payload, message.OccurredOnUtc),
                    cancellationToken);

                message.MarkAsProcessed(timeProvider.GetUtcNow().UtcDateTime);
            }
        }
        finally
        {
            await dbContext.SaveChangesAsync(CancellationToken.None);
            await transaction.CommitAsync(CancellationToken.None);
        }

        return messages.Count;
    }
}
