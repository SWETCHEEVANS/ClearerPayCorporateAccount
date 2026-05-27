namespace SwetcheCorporate.Application.DTOs;

public class ExternalBalanceResponse
{
    public bool IsSuccess { get; set; }
    public string AccountNumber { get; set; } = default!;
    public string CurrencyCode { get; set; } = default!;
    public decimal Balance { get; set; }
    public DateTime AsAtUtc { get; set; }
}
