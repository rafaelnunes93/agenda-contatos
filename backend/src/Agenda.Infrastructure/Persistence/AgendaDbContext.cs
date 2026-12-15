using Agenda.Application.Abstractions.Data;
using Agenda.Domain.Contacts;
using Agenda.Domain.Users;
using Agenda.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Agenda.Infrastructure.Persistence;

internal sealed class AgendaDbContext(DbContextOptions<AgendaDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Contact> Contacts => Set<Contact>();

    public DbSet<User> Users => Set<User>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } postgres)
        {
            throw new UniqueConstraintException(postgres.ConstraintName, exception);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("unaccent");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AgendaDbContext).Assembly);
    }
}
