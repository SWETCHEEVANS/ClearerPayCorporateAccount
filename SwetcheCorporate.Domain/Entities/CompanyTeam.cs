using System.ComponentModel.DataAnnotations;

namespace SwetcheCorporate.Domain.Entities
{
    public class CompanyTeam
    {
        [Key]
        public Guid Id { get; set; }

        // The corporate workspace context
        public Guid BusinessId { get; set; }
        public Business? Business { get; set; }

        // The identity of the invited teammate
        public string SwetcheID { get; set; } = string.Empty;
        public Users? User { get; set; }

        // The dynamic role configuration assigned to this teammate inside this business
        public Guid RoleId { get; set; }
        public Role? Role { get; set; }

        public string InvitationStatus { get; set; } = "PENDING"; // PENDING, ACTIVE, REVOKED
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}