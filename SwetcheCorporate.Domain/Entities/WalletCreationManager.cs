namespace SwetcheCorporate.Domain.Entities
{
    public class WalletCreationManager
    {
        public long Id { get; set; }
        public required string SwetcheID { get; set; }
        public required string RegNumber { get; set; }
        public required string CurrencyCode { get; set; }
        public required string WalletType { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; } 
        public required string Status { get; set; } = "Pending Approval";
        public string? Remark { get; set; }
    }
}
