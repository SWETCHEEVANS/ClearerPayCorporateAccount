using SwetcheCorporate.Application.DTOs;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface IAdminRoleManagementService
    {
        Task<ServiceResponse<Guid>> CreatePrivilegeAsync(CreatePrivilegeDto dto, CancellationToken ct);
        Task<ServiceResponse<List<PrivilegeDto>>> GetAllPrivilegesAsync(CancellationToken ct);
    
        /// <summary>
        /// Provisions a new configurable role inside the system database and maps its core permissions.
        /// </summary>
        Task<ServiceResponse<Guid>> CreateRoleAsync(CreateRoleDto dto, CancellationToken ct);

        /// <summary>
        /// Rewrites and updates fine-grained privilege mapping matrices for a target role entity.
        /// </summary>
        Task<ServiceResponse<bool>> UpdateRolePrivilegesAsync(
            Guid roleId,
            UpdateRolePrivilegesDto dto,
            CancellationToken ct
        );
        Task<ServiceResponse<List<RoleDto>>> GetAllRolesAsync(CancellationToken ct);
        Task<ServiceResponse<RoleDto>> GetRoleByIdAsync(Guid roleId, CancellationToken ct);
    }
}
