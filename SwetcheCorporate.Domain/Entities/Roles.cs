using System.ComponentModel.DataAnnotations;

namespace SwetcheCorporate.Domain.Entities
{
    public class Role
    {
        [Key]
        public Guid Id { get; set; }
        public required string RoleName { get; set; } // e.g., "ComplianceOfficer"
        public string Description { get; set; } = string.Empty;
        public bool IsSystemRole { get; set; } = false; // Protects core roles (like SuperAdmin) from being deleted by accident
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // Navigation properties
        public ICollection<RolePrivilege> RolePrivileges { get; set; } = new List<RolePrivilege>();
    }

    public class Privilege
    {
        [Key]
        public Guid Id { get; set; }
        public required string Name { get; set; } // e.g., "VIEW_CUSTOMERS"
        public string Description { get; set; } = string.Empty; // e.g., "Allows viewing the customer onboarding directory"
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // Navigation property for EF Core
        public ICollection<RolePrivilege> RolePrivileges { get; set; } = new List<RolePrivilege>();
    }

    public class RolePrivilege
    {
        public Guid RoleId { get; set; }
        public Role? Role { get; set; }
        public Guid PrivilegeId { get; set; }
        public Privilege? Privilege { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    }
}
