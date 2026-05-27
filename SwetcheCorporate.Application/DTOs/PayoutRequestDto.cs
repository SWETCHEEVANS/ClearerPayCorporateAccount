namespace SwetcheCorporate.Application.DTOs;

public class PayoutRequestDto
{
    // Source of funds
    public string SwetcheID { get; set; } = string.Empty;
    public string SourceAccountNumber { get; set; } = string.Empty;

    // Beneficiary Details (From your Account Enquiry step)
    public string BeneficiaryAccountNo { get; set; } = string.Empty;
    public string BeneficiaryAccountName { get; set; } = string.Empty;
    public string BankCode { get; set; } = string.Empty; // This is the NIP Code (e.g., 000014)
    public string KycLevel { get; set; } = "1";

    // Transaction Details
    public decimal Amount { get; set; }
    public string Narration { get; set; } = "Transfer from Swetche";
    
    // Safety
    public string ClientReference { get; set; } = string.Empty; // Frontend-generated unique ID to prevent double-clicks
}