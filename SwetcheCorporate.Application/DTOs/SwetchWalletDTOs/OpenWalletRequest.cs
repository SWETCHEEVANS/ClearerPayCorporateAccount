namespace SwetcheCorporate.Application.DTOs;

// For /auth/gettoken
public class WalletAuthRequest
{
    public string? AppId { get; set; } = string.Empty;
    public string? AppKey { get; set; } = string.Empty;
}

public class SwetcheWalletAuthResponse
{
    public string Token { get; set; } = string.Empty;
}

// For /wallet/open-account
public class OpenWalletRequest
{
    public string CustomerId { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = "NGN";
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountReference { get; set; } = string.Empty;
}

public class GetCustomerWalletDto
{
    public string SwetcheID { get; set; } = default!;
}

public class WalletDetailsDto
{
    public string CustomerID { get; set; } = default!;
    public string AccountNumber { get; set; } = default!;
    public string AccountReference { get; set; } = default!;
    public string CurrencyCode { get; set; } = default!;
    public decimal Balance { get; set; }
    public DateTime CreatedAt { get; set; }
}
