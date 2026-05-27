namespace SwetcheCorporate.Domain.Config;

public class EmailConfig
{
    public const string SectionName = "EmailConfig";
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string Auth { get; set; } = string.Empty;
    public string TLS { get; set; } = string.Empty;
}