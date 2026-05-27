namespace SwetcheCorporate.Infrastructure.Configuration;

public class EmailSettings
{
    public const string SectionName = "EmailSettings";
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty; // This is your Server Token
    public string From { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
}
