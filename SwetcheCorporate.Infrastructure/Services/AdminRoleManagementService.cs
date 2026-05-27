using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Infrastructure.Services
{
    public class AdminRoleManagementService : IAdminRoleManagementService
    {
        private readonly ISwetchDbContext _context;
        private readonly ILogger<AdminRoleManagementService> _logger;

        public AdminRoleManagementService(
            ISwetchDbContext context,
            ILogger<AdminRoleManagementService> logger
        )
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ServiceResponse<Guid>> CreatePrivilegeAsync(
            CreatePrivilegeDto dto,
            CancellationToken ct
        )
        {
            _logger.LogInformation("Creating new permission resource: {PrivilegeName}", dto.Name);

            try
            {
                var privilegeExists = await _context.Privileges.AnyAsync(
                    p => p.Name.ToLower() == dto.Name.ToLower(),
                    ct
                );

                if (privilegeExists)
                    return new ServiceResponse<Guid>
                    {
                        Code = 400,
                        Message = "This specific privilege token already exists.",
                    };

                var newPrivilege = new Privilege
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Description = dto.Description,
                };

                _context.Privileges.Add(newPrivilege);
                await _context.SaveChangesAsync(ct);

                return new ServiceResponse<Guid>
                {
                    Code = 200,
                    Message = "Privilege registered cleanly.",
                    Data = newPrivilege.Id,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to persist new permission registry item.");
                return new ServiceResponse<Guid> { Code = 500, Message = ex.Message };
            }
        }

        public async Task<ServiceResponse<List<PrivilegeDto>>> GetAllPrivilegesAsync(
            CancellationToken ct
        )
        {
            try
            {
                var privileges = await _context
                    .Privileges.AsNoTracking()
                    .Select(p => new PrivilegeDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Description = p.Description,
                    })
                    .ToListAsync(ct);

                return new ServiceResponse<List<PrivilegeDto>>
                {
                    Code = 200,
                    Message = "Success.",
                    Data = privileges,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load permissions catalog.");
                return new ServiceResponse<List<PrivilegeDto>> { Code = 500, Message = ex.Message };
            }
        }

        // 1. Create a dynamic new role and map its initial permissions
        public async Task<ServiceResponse<Guid>> CreateRoleAsync(
            CreateRoleDto dto,
            CancellationToken ct
        )
        {
            _logger.LogInformation(
                "Admin initializing creation of new security role: '{RoleName}'",
                dto.RoleName
            );

            try
            {
                var roleExists = await _context.Roles.AnyAsync(
                    r => r.RoleName.ToLower() == dto.RoleName.ToLower(),
                    ct
                );
                if (roleExists)
                    return new ServiceResponse<Guid>
                    {
                        Code = 400,
                        Message = "A role matching that identifier already exists.",
                    };

                var newRole = new Role
                {
                    Id = Guid.NewGuid(),
                    RoleName = dto.RoleName,
                    Description = dto.Description,
                };

                _context.Roles.Add(newRole);

                if (dto.PrivilegeIds.Any())
                {
                    foreach (var privId in dto.PrivilegeIds)
                    {
                        _context.RolePrivileges.Add(
                            new RolePrivilege { RoleId = newRole.Id, PrivilegeId = privId }
                        );
                    }
                }

                await _context.SaveChangesAsync(ct);
                return new ServiceResponse<Guid>
                {
                    Code = 200,
                    Message = "Role configured successfully.",
                    Data = newRole.Id,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to provision configured runtime security permissions."
                );
                return new ServiceResponse<Guid> { Code = 500, Message = ex.Message };
            }
        }

        // 2. Update privileges assigned to an existing role (Add/Remove mapping adjustments)
        public async Task<ServiceResponse<bool>> UpdateRolePrivilegesAsync(
            Guid roleId,
            UpdateRolePrivilegesDto dto,
            CancellationToken ct
        )
        {
            _logger.LogInformation(
                "Updating privilege mappings for Target Role ID: {RoleId}",
                roleId
            );

            try
            {
                var roleExists = await _context.Roles.AnyAsync(r => r.Id == roleId, ct);
                if (!roleExists)
                    return new ServiceResponse<bool>
                    {
                        Code = 404,
                        Message = "Target configuration role entity not found.",
                    };

                var existingMaps = await _context
                    .RolePrivileges.Where(rp => rp.RoleId == roleId)
                    .ToListAsync(ct);
                _context.RolePrivileges.RemoveRange(existingMaps);

                foreach (var privId in dto.PrivilegeIds)
                {
                    _context.RolePrivileges.Add(
                        new RolePrivilege { RoleId = roleId, PrivilegeId = privId }
                    );
                }

                await _context.SaveChangesAsync(ct);
                return new ServiceResponse<bool>
                {
                    Code = 200,
                    Message = "Role assignments synchronized cleanly.",
                    Data = true,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to restructure role mapping matrices entries data.");
                return new ServiceResponse<bool>
                {
                    Code = 500,
                    Message = ex.Message,
                    Data = false,
                };
            }
        }

        // 🔥 3. Fetch all roles along with their assigned privilege details
        public async Task<ServiceResponse<List<RoleDto>>> GetAllRolesAsync(CancellationToken ct)
        {
            _logger.LogInformation("Fetching all system roles with associated privileges.");

            try
            {
                var roles = await _context
                    .Roles.AsNoTracking() // Performance boost for read-only queries
                    .Select(r => new RoleDto
                    {
                        Id = r.Id,
                        RoleName = r.RoleName,
                        Description = r.Description,
                        Privileges = _context
                            .RolePrivileges.Where(rp => rp.RoleId == r.Id)
                            .Select(rp => new PrivilegeDto
                            {
                                Id = rp.PrivilegeId,
                                Name = rp.Privilege.Name, // Assumes your navigation properties are set up
                                Description = rp.Privilege.Description,
                            })
                            .ToList(),
                    })
                    .ToListAsync(ct);

                return new ServiceResponse<List<RoleDto>>
                {
                    Code = 200,
                    Message = "Roles retrieved successfully.",
                    Data = roles,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching system roles.");
                return new ServiceResponse<List<RoleDto>> { Code = 500, Message = ex.Message };
            }
        }

        // 🔥 4. Fetch a specific single role details by its unique identifier
        public async Task<ServiceResponse<RoleDto>> GetRoleByIdAsync(
            Guid roleId,
            CancellationToken ct
        )
        {
            _logger.LogInformation("Fetching role details for Role ID: {RoleId}", roleId);

            try
            {
                var role = await _context
                    .Roles.AsNoTracking()
                    .Where(r => r.Id == roleId)
                    .Select(r => new RoleDto
                    {
                        Id = r.Id,
                        RoleName = r.RoleName,
                        Description = r.Description,
                        Privileges = _context
                            .RolePrivileges.Where(rp => rp.RoleId == r.Id)
                            .Select(rp => new PrivilegeDto
                            {
                                Id = rp.PrivilegeId,
                                Name = rp.Privilege.Name,
                                Description = rp.Privilege.Description,
                            })
                            .ToList(),
                    })
                    .FirstOrDefaultAsync(ct);

                if (role == null)
                {
                    return new ServiceResponse<RoleDto>
                    {
                        Code = 404,
                        Message = "The specified role does not exist.",
                    };
                }

                return new ServiceResponse<RoleDto>
                {
                    Code = 200,
                    Message = "Role retrieved successfully.",
                    Data = role,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching Role ID: {RoleId}", roleId);
                return new ServiceResponse<RoleDto> { Code = 500, Message = ex.Message };
            }
        }
    }
}
