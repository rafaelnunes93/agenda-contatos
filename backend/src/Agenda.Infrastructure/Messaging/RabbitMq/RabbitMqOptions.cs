using System.ComponentModel.DataAnnotations;

namespace Agenda.Infrastructure.Messaging.RabbitMq;

internal sealed class RabbitMqOptions
{
    public const string SectionName = "RabbitMq";

    public bool Enabled { get; init; }

    [Required]
    public string Host { get; init; } = "localhost";

    [Range(1, 65535)]
    public int Port { get; init; } = 5672;

    [Required]
    public string Username { get; init; } = "guest";

    [Required]
    public string Password { get; init; } = "guest";

    [Required]
    public string Exchange { get; init; } = "agenda.events";
}
