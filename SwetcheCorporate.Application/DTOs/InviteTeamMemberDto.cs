using System.ComponentModel.DataAnnotations;

namespace SwetcheCorporate.Application.DTOs
{
    public class InviteTeamMemberDto
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string Geneder { get; set; } = string.Empty;

        [Required]
        public Guid TargetRoleId { get; set; } // The ID of the configured database role
    }
}
