namespace SwetcheCorporate.Application.DTOs;

public class TransactionReceiptDto
{
    public string TransactionReference { get; set; } = string.Empty;
    public string ExternalReference { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; }
    
    // Financial Breakdown
    public decimal PrincipalAmount { get; set; }
    public decimal TransactionFee { get; set; }
    public decimal TotalDebited { get; set; }
    public string Currency { get; set; } = "NGN";

    // Counterparty Info
    public string BeneficiaryName { get; set; } = string.Empty;
    public string BeneficiaryAccount { get; set; } = string.Empty;
    public string BeneficiaryBank { get; set; } = string.Empty;
    
    public string Status { get; set; } = "Successful";
    public string Narration { get; set; } = string.Empty;
}