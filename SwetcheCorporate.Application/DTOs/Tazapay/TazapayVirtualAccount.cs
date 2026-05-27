using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SwetcheCorporate.Application.DTOs.Tazapay;

public class TazapayVirtualWalletRequestDTO
{
    [Required]
    public string SwetcheID { get; set; } = string.Empty;

    [Required]
    public string BusinessID { get; set; } = string.Empty;

    [Required]
    public string TazapayEntityID { get; set; } = string.Empty;

    [StringLength(3, ErrorMessage = "Currency code must be 3 characters.")]
    public string CurrencyCode { get; set; } = string.Empty; // e.g., USD, EUR

    [StringLength(2, ErrorMessage = "Country code must be 2 characters.")]
    public string CountryCode { get; set; } = string.Empty; // e.g., US, GB
}

public class TazapayVirtualAccount
{
    public long Id { get; set; }
    public string SwetcheID { get; set; } = string.Empty;
    public string TazapayEntityId { get; set; } = string.Empty; // Tazapay's unique ID for this user
    public string AccountName { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty; // e.g., USD, EUR
    public string BankName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string RoutingNumber { get; set; } = string.Empty;
    public string SwiftCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public record TazapayCollectionRequest
{
    public string type { get; set; }
    public string payment_method_type { get; set; }
    public string country { get; set; }
    public List<string> currencies { get; set; }
    public string description { get; set; }
    public string alias { get; set; }
}

public record TazapayCollectionResponse
{
    public string id { get; set; }
    public string @object { get; set; }
    public string type { get; set; }
    public string payment_method_type { get; set; }
    public string country { get; set; }
    public List<string> currencies { get; set; }
    public string status { get; set; }
    public string alias { get; set; }
    public string description { get; set; }
    public VirtualAccount virtual_account { get; set; }
    public List<Request> requests { get; set; }
    public string status_description { get; set; }
    public Metadata metadata { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
}

public class VirtualAccount
{
    public string account_holder_name { get; set; }
    public string account_number { get; set; }
    public string iban { get; set; }
    public string bank_name { get; set; }
    public string bank_branch { get; set; }
    public BankAddress bank_address { get; set; }
    public BankCodes bank_codes { get; set; }
    public bool account_reenablement_supported { get; set; }
}

public class BankAddress
{
    public string address_line_1 { get; set; }
    public string city { get; set; }
    public string country { get; set; }
}

public class BankCodes
{
    public string routing_code { get; set; }
    public string swift_code { get; set; }
}

public class Metadata { }

public class Request
{
    public string id { get; set; }
    public string @object { get; set; }
    public string collection_account_id { get; set; }
    public string type { get; set; }
    public string status { get; set; }
    public List<string> requested_currencies { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
    public string status_description { get; set; }
}

public class TazapayBalanceRequest
{
    public string tazapay_entity_id { get; set; }
    public string currency { get; set; }
}

public class TazapayBalanceResponse
{
    public string status { get; set; }
    public string message { get; set; }
    public TazapayBalanceData data { get; set; }
}

public class TazapayBalanceData
{
    public int amount { get; set; }
    public DateTime created_at { get; set; }
    public string currency { get; set; }
    public string description { get; set; }
    public List<FeeDetail> fee_details { get; set; }
    public List<FxConversion> fx_conversions { get; set; }
    public string id { get; set; }
    public BalanceMetadata metadata { get; set; }
    public Net net { get; set; }
    public string @object { get; set; }
    public string operation_type { get; set; }
    public string source { get; set; }
    public string type { get; set; }
}

public class FeeDetail
{
    public int amount { get; set; }
    public string currency { get; set; }
    public string type { get; set; }
}

public class Final
{
    public int amount { get; set; }
    public string currency { get; set; }
}

public class FxConversion
{
    public double exchange_rate { get; set; }
    public Final final { get; set; }
    public Initial initial { get; set; }
}

public class Initial
{
    public int amount { get; set; }
    public string currency { get; set; }
}

public class BalanceMetadata { }

public class Net
{
    public int amount { get; set; }
    public string currency { get; set; }
}
