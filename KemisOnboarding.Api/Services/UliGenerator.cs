using System.Security.Cryptography;

namespace KemisOnboarding.Api.Services;

/// <summary>
/// ULI format: KEN-YYYY-CC-XXXXXXXX-D
/// YYYY = admission year, CC = 3-digit county code,
/// XXXXXXXX = 8 random A-Z/0-9 characters, D = Luhn mod-36 check character.
/// </summary>
public static class UliGenerator
{
    private const string Alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const int SequenceLength = 8;

    public static string Generate(int year, string countyCode)
    {
        if (year < 2000 || year > 9999)
            throw new ArgumentOutOfRangeException(nameof(year));

        if (countyCode is null ||
            countyCode.Length != 3 ||
            !countyCode.All(char.IsAsciiDigit))
            throw new ArgumentException("County code must be 3 digits.", nameof(countyCode));

        var sequence = RandomSequence();
        var body = $"{year:D4}{countyCode}{sequence}";

        return $"KEN-{year:D4}-{countyCode}-{sequence}-{CheckCharacter(body)}";
    }

    public static bool IsValid(string? uli)
    {
        if (string.IsNullOrWhiteSpace(uli))
            return false;

        var parts = uli.Trim().ToUpperInvariant().Split('-');

        if (parts.Length != 5 || parts[0] != "KEN") return false;
        if (parts[1].Length != 4 || !parts[1].All(char.IsAsciiDigit)) return false;
        if (parts[2].Length != 3 || !parts[2].All(char.IsAsciiDigit)) return false;
        if (parts[3].Length != SequenceLength || !parts[3].All(c => Alphabet.Contains(c))) return false;
        if (parts[4].Length != 1 || !Alphabet.Contains(parts[4][0])) return false;

        var body = parts[1] + parts[2] + parts[3];

        return CheckCharacter(body) == parts[4][0];
    }

    private static string RandomSequence()
    {
        var chars = new char[SequenceLength];

        for (var i = 0; i < chars.Length; i++)
        {
            chars[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        }

        return new string(chars);
    }

    // Luhn mod-36 check character
    private static char CheckCharacter(string body)
    {
        const int n = 36;
        var factor = 2;
        var sum = 0;

        for (var i = body.Length - 1; i >= 0; i--)
        {
            var addend = factor * Alphabet.IndexOf(body[i]);
            factor = factor == 2 ? 1 : 2;
            sum += addend / n + addend % n;
        }

        return Alphabet[(n - sum % n) % n];
    }
}