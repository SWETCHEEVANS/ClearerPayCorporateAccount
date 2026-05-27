using System.Text.Json.Serialization;

namespace SwetcheCorporate.Application.DTOs;

public class KrediTransferRequest
{
    public string Transaction_reference { get; set; } = string.Empty;

    public string transaction_amount { get; set; } = string.Empty;

    public string beneficiary_account_no { get; set; } = string.Empty;

    public string beneficiary_account_name { get; set; } = string.Empty;

    public string beneficiary_entity_code { get; set; } = string.Empty;

    public string beneficiary_kyc_level { get; set; } = "1";

    public string narration { get; set; } = string.Empty;
}
