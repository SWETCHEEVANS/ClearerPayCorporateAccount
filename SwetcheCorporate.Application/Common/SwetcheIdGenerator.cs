namespace SwetcheCorporate.Application.Common;

public static class SwetcheIdGenerator
{
    private static readonly Random _random = new();
    private const string Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    public static string Generate()
    {
        // Generates a 10-character string like "SW7829KL01"
        return new string(Enumerable.Repeat(Chars, 10)
            .Select(s => s[_random.Next(s.Length)]).ToArray());
    }
}