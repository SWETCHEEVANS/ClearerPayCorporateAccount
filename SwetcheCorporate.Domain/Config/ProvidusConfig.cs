namespace SwetcheCorporate.Domain.Config;

public class ProvidusConfig
{
    public string BaseUrl { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string Signature { get; set; }
}