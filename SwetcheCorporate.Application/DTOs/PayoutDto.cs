using System.ComponentModel.DataAnnotations;

namespace SwetcheCorporate.Application.DTOs;

// 1. Maker: The Request for Payout
public record InternalPayoutReqDto([Required] InternalPayoutDto request, string User);

public record ExternalPayoutReqDto([Required] ExternalPayoutDto request, string User);

public record InternalPayoutDto(
    [Required] string SwetcheID,
    [Required] string AccountNumber,
    [Required][StringLength(3)] string CurrencyCode, // e.g., NGN, USD
    [Range(0.01, double.MaxValue)] decimal Amount,
    [Range(0.01, double.MaxValue)] decimal ServiceFee,
    [Range(0.01, double.MaxValue)] decimal TotalDebitAmount,
    [Required] string BeneficiaryName,
    [Required] string BeneficiaryAccount,
    [Required] string BeneficiaryBankName,
    [Required] string BankCode,
    string Narration
);

public class ExternalPayoutDto
{
    public string SwetcheID { get; set; } = string.Empty;
    public string SourceWalletAccount { get; set; } = string.Empty;
    public string beneficiary { get; set; }
    public string beneficiary_details { get; set; }
    public int amount { get; set; }
    public string currency { get; set; }
    public string holding_currency { get; set; }
    public string type { get; set; }
    public string charge_type { get; set; }
    public string purpose { get; set; }
    public string reference_id { get; set; }
    public string transaction_description { get; set; }
    public string statement_descriptor { get; set; }
    public string quote { get; set; }
    public string on_behalf_of { get; set; }
    public decimal TotalDebitAmount { get; set; }
}


// 2. Checker: The Approval Request
public record PayoutApprovalDto(Guid TransactionReference, string User);

// 3. Checker: The Rejection Request
public record PayoutRejectionDto(Guid TransactionReference, string User, string Reason);

public record CancelPayoutDto(Guid TransactionReference, string User);

public record GetPayoutDto(Guid TransactionReference);

// 4. Response: Used for History/Listings
public record PayoutResponseDto
{
    public Guid TransactionReference { get; init; }
    public DateTime Date { get; init; }
    public string CurrencyCode { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string BeneficiaryName { get; init; } = string.Empty;
    public string BeneficiaryAccount { get; init; } = string.Empty;
    public string BeneficiaryBankName { get; init; } = string.Empty;
    public string TransactionStatus { get; init; } = string.Empty;
    public string Narration { get; init; } = string.Empty;
}
