namespace SwetcheCorporate.Application.DTOs.Tazapay;

public class TazapayQuoteRequest
{
    public string payout_type { get; set; }
    public PayoutInfo payout_info { get; set; }
    public PayoutLocal local { get; set; }
    public LocalPaymentNetwork local_payment_network { get; set; }
    public Wallet wallet { get; set; }
    public Swift swift { get; set; }
}

public class Swift
{
    public string charge_type { get; set; }
}

public class Wallet
{
    public string type { get; set; }
}

public class PayoutLocal
{
    public string fund_transfer_network { get; set; }
}

public class LocalPaymentNetwork
{
    public string type { get; set; }
}

public class PayoutInfo
{
    public int amount { get; set; }
    public string currency { get; set; }
}

public class TazapayQuoteResponse
{
    public string status { get; set; }
    public QuoteData data { get; set; }
}

public class QuoteData
{
    public decimal fx_rate { get; set; }
    public decimal fee_amount { get; set; }
    public decimal sender_amount { get; set; }
    public decimal receive_amount { get; set; }
    public string quote_id { get; set; } // Reference this ID when creating the actual payout
    public DateTime expiry_at { get; set; }
}
