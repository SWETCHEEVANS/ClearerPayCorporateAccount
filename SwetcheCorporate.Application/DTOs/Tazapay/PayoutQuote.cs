namespace SwetcheCorporate.Application.DTOs.Tazapay
{
    public class PayoutQuote
    {
        public string initial_currency { get; set; }
        public string final_currency { get; set; }
        public int initial_amount { get; set; }
        public int converted_amount { get; set; }
    }

    public class TazapayPayoutQuoteResponse
    {
        public string id { get; set; }
        public string @object { get; set; }
        public string initial_currency { get; set; }
        public string final_currency { get; set; }
        public int initial_amount { get; set; }
        public double exchange_rate { get; set; }
        public int converted_amount { get; set; }
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
        public DateTime valid_until { get; set; }
        public string status { get; set; }
    }
}
