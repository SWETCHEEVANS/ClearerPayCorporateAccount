namespace SwetcheCorporate.Application.DTOs
{
    public class ExternalPayoutsDTO
    {
        public string SwetcheID { get; set; } = string.Empty;
        public string SourceWalletAccount { get; set; } = string.Empty;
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
        public string quoteId { get; set; }
        public string on_behalf_of { get; set; }
    }
}
