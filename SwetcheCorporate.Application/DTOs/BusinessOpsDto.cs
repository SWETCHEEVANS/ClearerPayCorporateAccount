namespace SwetcheCorporate.Application.DTOs
{
    public class BusinessOpsDto : UpdateBusinessOpsDto
    {
        public required string SwetcheID { get; set; }
        public required int KYBStage { get; set; }
    }

    public class Country
    {
        public string CountryName { get; set; }
        public string OpsType { get; set; }
        public List<string> Partners { get; set; }
    }

    public class UpdateBusinessOpsDto
    {
        public required string BusinessId { get; set; }
        public required string RequireRegulatoryApproval { get; set; }
        public string? LicenseName { get; set; }
        public string? LicenseDocument { get; set; }
        public required string PurposeOfAccount { get; set; }
        public required string FundingMethodology { get; set; }
        public required string Clients { get; set; }
        public required string SourceOfFunds { get; set; }
        public required string CountryOfOperation { get; set; }
        public required string Type { get; set; }
        public required List<string> OpsPartners { get; set; }
        public List<Country> OpsCountry { get; set; }
    }
}
