namespace SwetcheCorporate.Domain.Entities
{
    public class UserSecretMgr
    {
        public long Id { get; set; }
        public string SwetcheID { get; set; } = string.Empty;
        public string TransactionSecret { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
