namespace SwetcheCorporate.Application.DTOs
{
    public class CreateRoleDto
    {
        public required string RoleName { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<Guid> PrivilegeIds { get; set; } = new List<Guid>();
    }

    public class UpdateRolePrivilegesDto
    {
        public List<Guid> PrivilegeIds { get; set; } = new List<Guid>();
    }

    public class PrivilegeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class RoleDto
    {
        public Guid Id { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<PrivilegeDto> Privileges { get; set; } = new();
    }

    public class CreatePrivilegeDto
    {
        public string Name { get; set; } = string.Empty; // e.g., "p2p:read-rates"
        public string Description { get; set; } = string.Empty; // e.g., "Allows viewing of Bybit live averages"
    }
}