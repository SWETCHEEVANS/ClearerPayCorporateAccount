namespace SwetcheCorporate.Application.DTOs;

public class KrediWebhookRequest
{
    public string Event { get; set; } = string.Empty;
    public KrediWebhookData Data { get; set; } = new();
}

public class KrediWebhookData
{
    public string Reference { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string SenderAccountNumber { get; set; } = string.Empty;
    public string BeneficiaryAccountNumber { get; set; } = string.Empty;
     public string BeneficiaryName { get; set; } = string.Empty;
    public string Currency { get; set; } = "NGN";
    public string Status { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string SenderBank { get; set; } = string.Empty;
    public string Narration { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; }
}
