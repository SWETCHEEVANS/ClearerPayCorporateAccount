using System.Text.Json.Serialization;
using SwetcheCorporate.Application.DTOs.External;

namespace SwetcheCorporate.Application.DTOs;

public record KrediCustomerRequest(
    string first_name,
    string last_name,
    string email,
    string phone,
    string bvn,
    string gender,
    string address,
    string date_of_birth
);

public record KrediResponse(string Status, string Message, KrediData Data);

public record KrediData(string AccountNumber, string AccountName, string BankName);

public record ApproveWalletCreationRequestDto(long Id, string ApprovedBy);

public class OpenAccountRequestDTO
{
    public required string SwetcheID { get; set; }
    public required string RegNumber { get; set; }
    public required KrediCustomerAccountOpen details { get; set; }
    public required string ApprovedBy { get; set; }
}

public record ApproveOnboardingDTO(string SwetcheID, string RegNumber, string ApprovedBy);

public record OpenInternalWalletRequestDTO(string SwetcheID, string RcNumber, string Currency);

public class ApproveInternalWalletRequestDTO
{
    public required string SwetcheID { get; set; }
    public required string AccountNumber { get; set; }
    public required string UpdatedBy { get; set; }
}

public class DeclineWalletRequestDTO : ApproveInternalWalletRequestDTO
{
    public required long Id { get; set; }
    public required string Remark { get; set; }
}

public record RejectInternalWalletRequestDTO(
    string SwetcheID,
    string AccountNumber,
    string UpdatedBy,
    string Remark
);

public record KrediAccountOpen(
    string organisation_name,
    string phone_no,
    string email,
    string country,
    string address,
    string rc_number,
    string type_of_business,
    string date_of_incorporation,
    string cac_document,
    string bvn,
    string poi_document
);

public class KrediCustomerAccountOpen
{
    public required string first_name { get; set; }
    public required string middle_name { get; set; }
    public required string phone { get; set; }
    public required string last_name { get; set; }
    public required string email { get; set; }
    public required string gender { get; set; }
    public required string country { get; set; }
    public required string address { get; set; }
    public required string bvn { get; set; }
}

public class Data
{
    public string id { get; set; }
    public string firstName { get; set; }
    public string lastName { get; set; }
    public string phoneNo { get; set; }
    public object gender { get; set; }
    public string email { get; set; }
    public string? externalId { get; set; }
    public string country { get; set; }
    public string address { get; set; }
    public string nuban { get; set; }
    public string bvn { get; set; }
    public object savingsId { get; set; }
    public object balance { get; set; }
    public string created_at { get; set; }
}

public class KrediAccountResponse
{
    public int Status { get; set; }
    public string Message { get; set; }
    public KrediAccountData Data { get; set; }
}

public class KrediAccountData
{
    public string Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PhoneNo { get; set; }
    public string Gender { get; set; }
    public string Email { get; set; }
    public int? ExternalId { get; set; }
    public string Country { get; set; }
    public string Address { get; set; }
    public string Nuban { get; set; }
    public string Bvn { get; set; }
    public string SavingsId { get; set; }
    public object Balance { get; set; }

    [JsonPropertyName("created_at")]
    public string CreatedAt { get; set; }
}

public class KrediCustomerAccountOpenResponse
{
    public int status { get; set; }
    public string message { get; set; }
    public Data data { get; set; }
}

public class OpenAccountResponse
{
    public int status { get; set; }
    public string message { get; set; }
    public VirtualAccountDetails data { get; set; }
}

public class OpenForeignWalletResponse
{
    public int status { get; set; }
    public string message { get; set; }
    public ForeignVirtualWalletDetails data { get; set; }
}

public class AccountStatusUpdateResponse
{
    public string status { get; set; }
    public string message { get; set; }
    public string AccountNumber { get; set; }
     public string AccountReference { get; set; }
}

public class ResponseData
{
    public string id { get; set; }
    public string organisation_name { get; set; }
    public string phone_no { get; set; }
    public string email { get; set; }
    public string country { get; set; }
    public string address { get; set; }
    public string rc_number { get; set; }
    public string type_of_business { get; set; }
    public string date_of_incorporation { get; set; }
    public string nuban { get; set; }
    public List<UseraData> user { get; set; }
}

public class UseraData
{
    public string id { get; set; }
    public string firstName { get; set; }
    public string lastName { get; set; }
    public string middleName { get; set; }
    public string email { get; set; }
    public string phone { get; set; }
    public string gender { get; set; }
    public string role { get; set; }
}

public class KrediBankListResponse
{
    public int status { get; set; }
    public string message { get; set; }
    public List<BankData> data { get; set; }
}

public class BankData
{
    public string bankName { get; set; }
    public string bankCode { get; set; }
}

public record NameEnquiryRequest(string bankCode, string accountNumber);

public class NameEnquiryResponse
{
    public int status { get; set; }
    public string message { get; set; }
    public NameEnquiryData data { get; set; }
}

public class NameEnquiryData
{
    public string accountName { get; set; }
    public string accountNumber { get; set; }
    public string bankCode { get; set; }
}

public record NameEnquiryDto(string BankCode, string AccountNumber);

public class TransferResponse
{
    public int status { get; set; }
    public string message { get; set; }
    public TransferData data { get; set; }
}

public class TransferData
{
    public int code { get; set; }
    public string transactionId { get; set; }
    public string transactionRef { get; set; }
    public string sessionId { get; set; }
    public string yourReference { get; set; } // This maps to your unique reference
    public string responseStatus { get; set; }
    public string message { get; set; }
}

public class TransferRequestDto
{
    public string Reference { get; set; }
    public decimal Amount { get; set; }
    public string BeneficiaryAccountNumber { get; set; }
    public string BeneficiaryAccountName { get; set; }
    public string BeneficiaryBankCode { get; set; }
    public string BeneficiaryKycLevel { get; set; } = "2";
    public string Narration { get; set; }
}

public class VerifyTransactionResponse
{
    public int status { get; set; }
    public string message { get; set; }
    public TransactionWrapper data { get; set; }
}

public class TransactionWrapper
{
    // Kredi nests the actual list inside another 'data' field
    public List<TransactionDetail> data { get; set; }
    public PaginationLinks links { get; set; }
    public PaginationMeta meta { get; set; }
}

public class TransactionDetail
{
    public string krediReference { get; set; }
    public string yourReference { get; set; }
    public string beneficiaryName { get; set; }
    public string beneficiaryAccountNumber { get; set; }
    public string beneficiaryBankCode { get; set; }
    public decimal transactionAmount { get; set; }
    public string transaction_status_message { get; set; }
    public string sessionId { get; set; }
    public DateTime created_at { get; set; }
    public StatusDetail status { get; set; }
}

public class StatusDetail
{
    public int code { get; set; }
    public string status_message { get; set; }
}

// Helper classes for pagination (useful if you want to implement 'See More')
public class PaginationLinks
{
    public string first { get; set; }
    public string last { get; set; }
}

public class PaginationMeta
{
    public int total { get; set; }
    public int current_page { get; set; }
}

public class KrediWebhookPayload
{
    public string event_type { get; set; }
    public WebhookData data { get; set; }
}

public class WebhookData
{
    public string transactionRef { get; set; }
    public string yourReference { get; set; }
    public string status_message { get; set; }
    public decimal amount { get; set; }
}
