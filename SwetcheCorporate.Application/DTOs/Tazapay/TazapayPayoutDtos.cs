namespace SwetcheCorporate.Application.DTOs.Tazapay
{
    public class TazapayPayoutDtos
    {
        public TazapayPayoutRequest tazapayrequest { get; set; }
        public string currencyCode { get; set; }
        public string Country { get; set; }
    }

    public class TazapayPayoutRequest
    {
        public string beneficiary { get; set; }
        public object beneficiary_details { get; set; }
        public int amount { get; set; }
        public string currency { get; set; }
        public string holding_currency { get; set; }
        public string type { get; set; }
        public string charge_type { get; set; }
        public string purpose { get; set; }
        public string reference_id { get; set; }
        public string transaction_description { get; set; }
        public string statement_descriptor { get; set; }
        public List<object> documents { get; set; }
        public Local local { get; set; }
        public string quote { get; set; }
        public List<LogisticsTrackingDetail> logistics_tracking_details { get; set; }
        public string on_behalf_of { get; set; }
        public List<Item> items { get; set; }
    }

    public class Item
    {
        public string name { get; set; }
        public int quantity { get; set; }
        public int amount { get; set; }
        public string category { get; set; }
        public string description { get; set; }
    }

    public class Local
    {
        public string fund_transfer_network { get; set; }
    }

    public class LogisticsProvider
    {
        public string name { get; set; }
        public string code { get; set; }
    }

    public class LogisticsTrackingDetail
    {
        public string tracking_number { get; set; }
        public LogisticsProvider logistics_provider { get; set; }
    }

    public class TazapayPayoutResponse
    {
        public string status { get; set; }
        public string message { get; set; }
        public TazapayPayoutData data { get; set; }
    }

    public class Address
    {
        public string city { get; set; }
        public string country { get; set; }
        public string line1 { get; set; }
        public string line2 { get; set; }
        public string postal_code { get; set; }
        public string state { get; set; }
    }

    public class Bank
    {
        public string account_number { get; set; }
        public string account_type { get; set; }
        public TazapayPayoutBankCodes bank_codes { get; set; }
        public string bank_name { get; set; }
        public string branch_name { get; set; }
        public string country { get; set; }
        public string currency { get; set; }
        public bool firc_required { get; set; }
        public string purpose_code { get; set; }
    }

    public class TazapayPayoutBankCodes
    {
        public string aba_code { get; set; }
        public string swift_code { get; set; }
    }

    public class BeneficiaryDetails
    {
        public Address address { get; set; }
        public string destination { get; set; }
        public DestinationDetails destination_details { get; set; }
        public List<object> documents { get; set; }
        public string email { get; set; }
        public string name { get; set; }
        public Phone phone { get; set; }
        public string tax_id { get; set; }
        public string type { get; set; }
    }

    public class TazapayPayoutData
    {
        public int amount { get; set; }
        public string balance_transaction { get; set; }
        public string beneficiary { get; set; }
        public BeneficiaryDetails beneficiary_details { get; set; }
        public string charge_type { get; set; }
        public DateTime created_at { get; set; }
        public string currency { get; set; }
        public List<object> documents { get; set; }
        public string holding_currency { get; set; }
        public HoldingFxTransaction holding_fx_transaction { get; set; }
        public string id { get; set; }
        public Local local { get; set; }
        public object metadata { get; set; }
        public string mt103 { get; set; }
        public string @object { get; set; }
        public PayoutFxTransaction payout_fx_transaction { get; set; }
        public string purpose { get; set; }
        public string quote { get; set; }
        public List<object> confirmation_documents { get; set; }
        public string reference_id { get; set; }
        public string statement_descriptor { get; set; }
        public string status { get; set; }
        public string status_description { get; set; }
        public object failure { get; set; }
        public object tracking_details { get; set; }
        public string transaction_description { get; set; }
        public List<Item> items { get; set; }
        public string type { get; set; }
        public string on_behalf_of { get; set; }
        public List<LogisticsTrackingDetail> logistics_tracking_details { get; set; }
    }

    public class DestinationDetails
    {
        public Bank bank { get; set; }
        public string type { get; set; }
    }

    public class TazapayPayoutFinal
    {
        public int amount { get; set; }
        public string currency { get; set; }
    }

    public class HoldingFxTransaction
    {
        public double exchange_rate { get; set; }
        public TazapayPayoutFinal final { get; set; }
        public string id { get; set; }
        public TazapayPayoutInitial initial { get; set; }
        public string @object { get; set; }
    }

    public class TazapayPayoutInitial
    {
        public int amount { get; set; }
        public string currency { get; set; }
    }

    public class TazapayPayoutItem
    {
        public string name { get; set; }
        public int quantity { get; set; }
        public int amount { get; set; }
        public string category { get; set; }
        public string description { get; set; }
    }

    public class TazapayPayoutLocal
    {
        public string fund_transfer_network { get; set; }
    }

    public class TazapayPayoutLogisticsProvider
    {
        public string name { get; set; }
        public string code { get; set; }
    }

    public class TazapayPayoutLogisticsTrackingDetail
    {
        public string tracking_number { get; set; }
        public TazapayPayoutLogisticsProvider logistics_provider { get; set; }
    }

    public class PayoutFxTransaction
    {
        public int exchange_rate { get; set; }
        public TazapayPayoutFinal final { get; set; }
        public string id { get; set; }
        public TazapayPayoutInitial initial { get; set; }
        public string @object { get; set; }
    }

    public class Phone
    {
        public string calling_code { get; set; }
        public string number { get; set; }
    }
}
