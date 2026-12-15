namespace Agenda.Infrastructure.Persistence;

internal sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    public bool MigrateOnStartup { get; init; }

    public bool SeedDemoData { get; init; }
}
