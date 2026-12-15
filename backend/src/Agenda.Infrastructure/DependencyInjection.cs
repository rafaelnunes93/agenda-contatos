using Agenda.Application.Abstractions.Authentication;
using Agenda.Application.Abstractions.Data;
using Agenda.Application.Contacts;
using Agenda.Domain.Contacts;
using Agenda.Domain.Users;
using Agenda.Infrastructure.Authentication;
using Agenda.Infrastructure.Messaging;
using Agenda.Infrastructure.Messaging.RabbitMq;
using Agenda.Infrastructure.Outbox;
using Agenda.Infrastructure.Persistence;
using Agenda.Infrastructure.Persistence.Queries;
using Agenda.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;

namespace Agenda.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddSingleton(TimeProvider.System);

        return services
            .AddPersistence()
            .AddAuthenticationServices()
            .AddMessaging(configuration);
    }

    private static IServiceCollection AddPersistence(this IServiceCollection services)
    {
        services.AddOptions<DatabaseOptions>().BindConfiguration(DatabaseOptions.SectionName);

        services.AddSingleton(provider =>
        {
            var connectionString = provider.GetRequiredService<IConfiguration>().GetConnectionString("Database")
                ?? throw new InvalidOperationException("Connection string 'Database' is not configured.");

            return NpgsqlDataSource.Create(connectionString);
        });

        services.AddSingleton<DomainEventsToOutboxInterceptor>();

        services.AddDbContext<AgendaDbContext>((provider, options) => options
            .UseNpgsql(provider.GetRequiredService<NpgsqlDataSource>())
            .AddInterceptors(provider.GetRequiredService<DomainEventsToOutboxInterceptor>()));

        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<AgendaDbContext>());
        services.AddScoped<IContactRepository, ContactRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IContactQueries, ContactQueries>();
        services.AddScoped<DemoDataSeeder>();

        services.AddHealthChecks().AddDbContextCheck<AgendaDbContext>("database");

        return services;
    }

    private static IServiceCollection AddAuthenticationServices(this IServiceCollection services)
    {
        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<ITokenProvider, JwtTokenProvider>();

        return services;
    }

    private static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<OutboxOptions>()
            .BindConfiguration(OutboxOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddScoped<OutboxPublisher>();
        services.AddHostedService<OutboxProcessor>();

        var rabbitMq = configuration.GetSection(RabbitMqOptions.SectionName);

        if (!rabbitMq.GetValue<bool>(nameof(RabbitMqOptions.Enabled)))
        {
            services.AddSingleton<IEventBus, LogOnlyEventBus>();
            return services;
        }

        services.AddOptions<RabbitMqOptions>()
            .Bind(rabbitMq)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<RabbitMqConnection>();
        services.AddSingleton<IEventBus, RabbitMqEventBus>();
        services.AddHostedService<ContactEventsConsumer>();

        return services;
    }
}
