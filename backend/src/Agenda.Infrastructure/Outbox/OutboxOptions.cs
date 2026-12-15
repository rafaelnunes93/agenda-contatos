using System.ComponentModel.DataAnnotations;

namespace Agenda.Infrastructure.Outbox;

internal sealed class OutboxOptions
{
    public const string SectionName = "Outbox";

    [Range(1, 3600)]
    public int PollingIntervalSeconds { get; init; } = 5;

    [Range(1, 500)]
    public int BatchSize { get; init; } = 50;
}
