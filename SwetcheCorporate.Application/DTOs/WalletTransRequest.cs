namespace SwetcheCorporate.Application.DTOs;

public class WalletTransRequest
{
    public string accountNumber { get; set; } = string.Empty;
    public decimal amount { get; set; }
    public string reference { get; set; } = string.Empty;
}

public class WalletTransResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public string TransactionId { get; set; } = string.Empty; // The ID from the wallet system
}

public class ExternalBalanceRequest
{
    public string accountNumber { get; set; } = string.Empty; 
}