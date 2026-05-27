namespace SwetcheCorporate.Application.DTOs
{
    public class AdminCustomerViewDto
    {
        public string SwetcheID { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string RegistrationNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string OnboardingStatus { get; set; } = string.Empty; // "PENDING", "IN_PROGRESS", "COMPLETED"
        public bool IsIdentityVerified { get; set; } // Ties back to your Sumsub check!
        public DateTime CreatedAt { get; set; }
    }
}