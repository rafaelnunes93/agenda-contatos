using System.Text.RegularExpressions;
using Agenda.Domain.Abstractions;

namespace Agenda.Domain.Common;

public sealed partial record Email
{
    public const int MaxLength = 254;

    private Email(string value) => Value = value;

    public string Value { get; }

    public static Result<Email> Create(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return Errors.Required;
        }

        var value = input.Trim().ToLowerInvariant();

        if (value.Length > MaxLength)
        {
            return Errors.TooLong;
        }

        if (!Pattern().IsMatch(value))
        {
            return Errors.Invalid;
        }

        return new Email(value);
    }

    public override string ToString() => Value;

    [GeneratedRegex(@"^[a-z0-9_%+\-]+(?:\.[a-z0-9_%+\-]+)*@(?:[a-z0-9](?:[a-z0-9\-]*[a-z0-9])?\.)+[a-z]{2,}$")]
    private static partial Regex Pattern();

    public static class Errors
    {
        public static readonly Error Required = Error.Validation("Email.Required", "Informe o e-mail.");

        public static readonly Error TooLong = Error.Validation(
            "Email.TooLong", $"O e-mail deve ter no máximo {MaxLength} caracteres.");

        public static readonly Error Invalid = Error.Validation("Email.Invalid", "Informe um e-mail válido.");
    }
}
