namespace KemisOnboarding.Api.Services;

/// <summary>Maps a county name to its 3-digit code (001 Mombasa ... 047 Nairobi).</summary>
public static class KenyaCounties
{
    private static readonly string[] Names =
    {
        "Mombasa", "Kwale", "Kilifi", "Tana River", "Lamu", "Taita Taveta",
        "Garissa", "Wajir", "Mandera", "Marsabit", "Isiolo", "Meru",
        "Tharaka Nithi", "Embu", "Kitui", "Machakos", "Makueni", "Nyandarua",
        "Nyeri", "Kirinyaga", "Murang'a", "Kiambu", "Turkana", "West Pokot",
        "Samburu", "Trans Nzoia", "Uasin Gishu", "Elgeyo Marakwet", "Nandi",
        "Baringo", "Laikipia", "Nakuru", "Narok", "Kajiado", "Kericho",
        "Bomet", "Kakamega", "Vihiga", "Bungoma", "Busia", "Siaya", "Kisumu",
        "Homa Bay", "Migori", "Kisii", "Nyamira", "Nairobi"
    };

    private static readonly Dictionary<string, string> Codes = Build();

    private static Dictionary<string, string> Build()
    {
        var map = new Dictionary<string, string>();

        for (var i = 0; i < Names.Length; i++)
        {
            map[Normalize(Names[i])] = (i + 1).ToString("D3");
        }

        map["nairobicity"] = "047";
        return map;
    }

    public static string? GetCode(string? county)
    {
        if (string.IsNullOrWhiteSpace(county))
            return null;

        return Codes.TryGetValue(Normalize(county), out var code) ? code : null;
    }

    // Ignores case, spaces, hyphens, apostrophes and a trailing "County".
    private static string Normalize(string value)
    {
        var s = new string(value.Where(char.IsLetter).ToArray()).ToLowerInvariant();

        return s.EndsWith("county") ? s[..^6] : s;
    }
}