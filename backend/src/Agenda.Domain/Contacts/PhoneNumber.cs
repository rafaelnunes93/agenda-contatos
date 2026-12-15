using Agenda.Domain.Abstractions;

namespace Agenda.Domain.Contacts;

public sealed record PhoneNumber
{
    private const string CountryCode = "55";
    private const int LandlineLength = 10;
    private const int MobileLength = 11;

    private static readonly HashSet<string> AreaCodes =
    [
        "11", "12", "13", "14", "15", "16", "17", "18", "19",
        "21", "22", "24", "27", "28",
        "31", "32", "33", "34", "35", "37", "38",
        "41", "42", "43", "44", "45", "46", "47", "48", "49",
        "51", "53", "54", "55",
        "61", "62", "63", "64", "65", "66", "67", "68", "69",
        "71", "73", "74", "75", "77", "79",
        "81", "82", "83", "84", "85", "86", "87", "88", "89",
        "91", "92", "93", "94", "95", "96", "97", "98", "99"
    ];

    private PhoneNumber(string value) => Value = value;

    public string Value { get; }

    public static Result<PhoneNumber> Create(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return Errors.Required;
        }

        var digits = WithoutCountryCode(string.Concat(input.Where(char.IsAsciiDigit)));

        if (digits.Length is not (LandlineLength or MobileLength))
        {
            return Errors.Invalid;
        }

        if (!AreaCodes.Contains(digits[..2]))
        {
            return Errors.UnknownAreaCode;
        }

        return HasValidPrefix(digits) ? new PhoneNumber(digits) : Errors.Invalid;
    }

    public override string ToString() => Value;

    private static string WithoutCountryCode(string digits) =>
        digits.Length > MobileLength && digits.StartsWith(CountryCode, StringComparison.Ordinal)
            ? digits[CountryCode.Length..]
            : digits;

    private static bool HasValidPrefix(string digits)
    {
        var firstSubscriberDigit = digits[2];

        return digits.Length == MobileLength
            ? firstSubscriberDigit == '9'
            : firstSubscriberDigit is >= '2' and <= '5';
    }

    public static class Errors
    {
        public static readonly Error Required = Error.Validation("Phone.Required", "Informe o telefone.");

        public static readonly Error Invalid = Error.Validation(
            "Phone.Invalid", "Informe um telefone válido com DDD, fixo ou celular.");

        public static readonly Error UnknownAreaCode = Error.Validation(
            "Phone.UnknownAreaCode", "O DDD informado não existe.");
    }
}
