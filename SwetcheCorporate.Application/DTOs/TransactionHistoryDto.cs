namespace SwetcheCorporate.Application.DTOs;

public class TransactionHistoryDto
{
    public string Reference { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal Fee { get; set; }
    public string BeneficiaryAccountNumber { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;
    public string Narration { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty; // Success, Pending, Failed
    public DateTime Date { get; set; }
    public string TransactionType { get; set; } = "Debit";
}

public class TransactionFilterDto
{
    public string AccountNumber { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
