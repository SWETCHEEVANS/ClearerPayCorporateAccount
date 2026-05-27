namespace SwetcheCorporate.Application.Helpers;

public static class StringGenerator
{
   private static readonly Random _random = new Random();
    private const string AlphanumericChars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; 

    /// <summary>
    /// Generates a 10-character alphanumeric, uppercase string.
    /// </summary>
    public static string GenerateSwetcheID(int length = 10)
    {
        var result = new char[length];
        for (int i = 0; i < length; i++)
        {
            result[i] = AlphanumericChars[_random.Next(AlphanumericChars.Length)];
        }
        return new string(result);
    }

    /// <summary>
    /// Generates a random 10-digit numeric string.
    /// </summary>
    public static string GenerateTenDigitNumber()
    {
        long number = (long)(_random.NextDouble() * (9999999999 - 1000000000) + 1000000000);
        return number.ToString();
    }

    /// <summary>
    /// Generates a unique transaction reference with a prefix.
    /// Useful for 'yourReference' in Kredi calls.
    /// </summary>
    public static string GenerateTransactionRef(string prefix = "SWT")
    {
        var timestamp = DateTime.Now.ToString("yyMMddHHmm"); 
        var randomPart = _random.Next(1000, 9999).ToString(); 
        return $"{prefix}-{timestamp}-{randomPart}";
    }
}