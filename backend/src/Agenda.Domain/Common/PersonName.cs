using System.Text.RegularExpressions;
using Agenda.Domain.Abstractions;

namespace Agenda.Domain.Common;

public sealed partial record PersonName
{
    public const int MinLength = 2;
    public const int MaxLength = 120;

    private PersonName(string value) => Value = value;

    public string Value { get; }

    public static Result<PersonName> Create(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return Errors.Required;
        }

        var value = Whitespace().Replace(input.Trim(), " ");

        if (value.Length is < MinLength or > MaxLength)
        {
            return Errors.InvalidLength;
        }

        if (!value.Any(char.IsLetter))
        {
            return Errors.Invalid;
        }

        return new PersonName(value);
    }

    public override string ToString() => Value;

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();

    public static class Errors
    {
        public static readonly Error Required = Error.Validation("Name.Required", "Informe o nome.");

        public static readonly Error InvalidLength = Error.Validation(
            "Name.InvalidLength", $"O nome deve ter entre {MinLength} e {MaxLength} caracteres.");

        public static readonly Error Invalid = Error.Validation("Name.Invalid", "Informe um nome válido.");
    }
}
