using System.Security.Cryptography;
using Agenda.Application.Abstractions.Authentication;

namespace Agenda.Infrastructure.Authentication;

internal sealed class Pbkdf2PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private const int Iterations = 210_000;
    private const char Separator = '.';

    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA512;

    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, KeySize);

        return string.Join(Separator, Iterations, Convert.ToBase64String(salt), Convert.ToBase64String(key));
    }

    public bool Verify(string password, string passwordHash)
    {
        var parts = passwordHash.Split(Separator);

        Span<byte> salt = stackalloc byte[SaltSize];
        Span<byte> expectedKey = stackalloc byte[KeySize];

        var isWellFormed = parts.Length == 3
            && int.TryParse(parts[0], out _)
            && Convert.TryFromBase64String(parts[1], salt, out var saltLength) && saltLength == SaltSize
            && Convert.TryFromBase64String(parts[2], expectedKey, out var keyLength) && keyLength == KeySize;

        if (!isWellFormed)
        {
            return false;
        }

        var actualKey = Rfc2898DeriveBytes.Pbkdf2(password, salt, int.Parse(parts[0]), Algorithm, KeySize);

        return CryptographicOperations.FixedTimeEquals(actualKey, expectedKey);
    }
}
