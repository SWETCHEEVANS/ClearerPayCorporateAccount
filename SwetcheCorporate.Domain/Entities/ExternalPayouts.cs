namespace SwetcheCorporate.Domain.Entities
{
    public class ExternalPayouts
    {
        public long Id { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public Guid TransactionId { get; set; } = Guid.NewGuid();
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
}
