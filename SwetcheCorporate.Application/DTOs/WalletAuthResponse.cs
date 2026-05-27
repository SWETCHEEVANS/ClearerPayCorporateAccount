namespace SwetcheCorporate.Application.DTOs;

public class WalletAuthResponse
{
    public string Token { get; set; } = string.Empty;
    public int ExpiresIn { get; set; } // seconds
    public DateTime ExpiryTime { get; set; }
}