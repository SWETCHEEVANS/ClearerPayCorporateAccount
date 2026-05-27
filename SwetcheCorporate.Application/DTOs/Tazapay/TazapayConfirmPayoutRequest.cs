using System.Text.Json;

namespace SwetcheCorporate.Application.DTOs.Tazapay
{
    public class TazapayConfirmPayoutRequest { }

    public class TazapayConfirmRequest
    {
        // The 'id' returned in the Root object when you first created the payout
        public string payout_id { get; set; } = string.Empty;
    }

    public class TazapayConfirmResponse
    {
        public int amount { get; set; }
        public string balance_transaction { get; set; }
        public string beneficiary { get; set; }
        public BeneficiaryDetails beneficiary_details { get; set; }
        public string charge_type { get; set; }
        public List<object> confirmation_documents { get; set; }
        public DateTime created_at { get; set; }
        public string currency { get; set; }
        public List<object> documents { get; set; }
        public string holding_currency { get; set; }
        public HoldingFxTransaction holding_fx_transaction { get; set; }
        public string id { get; set; }
        public Local local { get; set; }
        public List<object> logistics_tracking_details { get; set; }
        public Metadata metadata { get; set; }
        public string mt103 { get; set; }
        public string @object { get; set; }
        public string on_behalf_of { get; set; }
        public PayoutFxTransaction payout_fx_transaction { get; set; }
        public string purpose { get; set; }
        public string reference_id { get; set; }
        public string source { get; set; }
        public string statement_descriptor { get; set; }
        public string status { get; set; }
        public string status_description { get; set; }
        public object failure { get; set; }
        public object tracking_details { get; set; }
        public string transaction_description { get; set; }
        public string type { get; set; }
    }

    public class TazapayWebhookEvent
    {
        public string id { get; set; } = string.Empty; // Event ID
        public string @event { get; set; } = string.Empty; // Event name, e.g., "payout.succeeded"
        public DateTime created_at { get; set; }
        public JsonElement data { get; set; } // The actual object (Payout, Account, etc.)
    }
}
