namespace SwetcheCorporate.Application.DTOs;

public class TokenRequest
{
    public string AppId { get; set; } = string.Empty;
    public string AppKey { get; set; } = string.Empty;
}

public class TokenResponse
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
