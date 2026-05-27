namespace SwetcheCorporate.Domain.Entities;

public class InternalPayouts
{
    public long Id { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public Guid TransactionId { get; set; } = Guid.NewGuid();
    public string SwetcheID { get; set; } = string.Empty;
    public string SourceWalletAccount { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;
    public string BeneficiaryAccountNumber { get; set; } = string.Empty;
    public string BeneficiaryBankName { get; set; } = string.Empty;
    public string? BeneficiaryBankCode { get; set; } = string.Empty;
    public string Narration { get; set; } = string.Empty;
    public decimal Amount { get; set; } // Financial best practice is decimal
    public decimal ServiceFee { get; set; }
    public decimal TotalDebitAmount { get; set; }
}
