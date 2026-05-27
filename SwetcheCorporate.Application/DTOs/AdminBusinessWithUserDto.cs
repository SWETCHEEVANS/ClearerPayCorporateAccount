namespace SwetcheCorporate.Application.DTOs
{
    public class AdminBusinessWithUserDto
    {
        // From Business Table
        public Guid BusinessId { get; set; }
        public string SwetcheID { get; set; } = string.Empty;
        public string BusinessName { get; set; } = string.Empty;
        public string RegistrationNumber { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public int KYBStage { get; set; }
        public string KYBStatus { get; set; } = string.Empty;
        public string? VirtualAccountNumber { get; set; }
        public DateTime BusinessCreatedAt { get; set; }

        // From Users Table (Joined via SwetcheID)
        public string OwnerFirstName { get; set; } = string.Empty;
        public string OwnerOtherNames { get; set; } = string.Empty;
        public string OwnerLastName { get; set; } = string.Empty;
        public string OwnerEmail { get; set; } = string.Empty;
        public string OwnerPhoneNumber { get; set; } = string.Empty;
    }
}