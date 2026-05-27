namespace SwetcheCorporate.Application.DTOs.Tazapay
{
    public class PayoutQuoteResponse
    {
        public string id { get; set; }
        public PayoutQuoteLocal local { get; set; }
        public PayoutQuoteLocalPaymentNetwork local_payment_network { get; set; }
        public string @object { get; set; }
        public string payout_type { get; set; }
        public HoldingInfo holding_info { get; set; }
        public PayoutQuotePayoutInfo payout_info { get; set; }
        public DestinationInfo destination_info { get; set; }
        public FeeInfo fee_info { get; set; }
        public ExchangeRates exchange_rates { get; set; }
        public DateTime valid_until { get; set; }
        public string status { get; set; }
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
        public PayoutQuoteWallet wallet { get; set; }
    }

    public class DestinationInfo
    {
        public string currency { get; set; }
        public int amount { get; set; }
    }

    public class ExchangeRates
    {
        public double holding_to_payout { get; set; }
        public int payout_to_destination { get; set; }
    }

    public class FeeInfo
    {
        public Fixed @fixed { get; set; }
        public Variable variable { get; set; }
    }

    public class Fixed
    {
        public int in_holding_currency { get; set; }
        public int in_payout_currency { get; set; }
    }

    public class HoldingInfo
    {
        public string currency { get; set; }
        public int amount { get; set; }
    }

    public class PayoutQuoteLocal
    {
        public string fund_transfer_network { get; set; }
    }

    public class PayoutQuoteLocalPaymentNetwork
    {
        public string payment_network { get; set; }
    }

    public class PayoutQuotePayoutInfo
    {
        public string currency { get; set; }
        public int amount { get; set; }
    }

    public class Variable
    {
        public int in_holding_currency { get; set; }
        public int in_payout_currency { get; set; }
    }

    public class PayoutQuoteWallet { }
}
