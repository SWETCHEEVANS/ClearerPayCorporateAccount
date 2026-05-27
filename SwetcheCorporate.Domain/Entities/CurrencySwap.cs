namespace SwetcheCorporate.Domain.Entities;

public class CurrencySwap
{
    public long Id { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string Reference { get; set; } = string.Empty; // Unique swap ref
    public string SwetcheID { get; set; } = string.Empty;
    public string BaseCurrency { get; set; } = string.Empty; // e.g., "USD"
    public string BaseAccountNumber { get; set; } = string.Empty;
    public string QuotedCurrency { get; set; } = string.Empty; // e.g., "NGN"
    public string QuoteAccountNumber { get; set; } = string.Empty;
    public decimal Rate { get; set; } // The exchange rate used
    public decimal Volume { get; set; } // Amount in BaseCurrency
    public decimal TotalAmount { get; set; } // Amount in QuotedCurrency (Volume * Rate)

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
