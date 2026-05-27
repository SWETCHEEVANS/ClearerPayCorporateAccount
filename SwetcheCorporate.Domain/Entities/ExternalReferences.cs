namespace SwetcheCorporate.Domain.Entities
{
    public class ExternalReferences
    {
        public long Id { get; set; }
        public string SwetcheID { get; set; } = string.Empty;
        public string BusinessId { get; set; } = string.Empty;
        public string ServiceProvider { get; set; } = string.Empty;
        public required string ExternalId { get; set; }
        public required DateTime CreatedAt { get; set; }
    }
}
