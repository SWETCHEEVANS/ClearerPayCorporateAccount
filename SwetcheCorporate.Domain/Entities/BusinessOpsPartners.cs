namespace SwetcheCorporate.Domain.Entities
{
    public class BusinessOpsPartners
    {
        public long Id { get; set; }
        public required string SwetcheID { get; set; }
        public required string BusinessId { get; set; }
        public required string SourceOfFunds { get; set; }
        public required string RequireRegulatoryApproval { get; set; }
        public string? LicenseName { get; set; }
        public string? LicenseDocument { get; set; }
        public required string PurposeOfAccount { get; set; }
        public required string FundingMethodology { get; set; }
        public required string Clients { get; set; }
        public required string CountryOfOperation { get; set; }
        public required string Type { get; set; }
        public required List<string> OpsPartners { get; set; }
        public required DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
