using System.ComponentModel.DataAnnotations;

namespace SwetcheCorporate.Domain.Entities
{
    public class OtpRecord
    {
        [Key]
        public long Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public DateTime Expiry { get; set; }
        public bool IsUsed { get; set; } = false;
        public string Purpose { get; set; } = string.Empty; // e.g., "PasswordReset", "EmailVerification"
    }
}
