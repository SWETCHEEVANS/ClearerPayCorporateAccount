using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Infrastructure.Services;

namespace SwetcheCorporate.Api.Controllers
{
    [ApiController]
    [Route("api/v1/admin")]
    // [Authorize(Roles = "Admin")] // Uncomment this line when your role-based authorization is live
    public class AdminManagementController : ControllerBase
    {
        private readonly IAdminManagementService _adminService; // Make sure this matches your interface name
        private readonly IAdminRoleManagementService _roleService;

        public AdminManagementController(
            IAdminManagementService adminService,
            IAdminRoleManagementService roleService
        )
        {
            _adminService = adminService;
            _roleService = roleService;
        }

        /// <summary>
        /// Retrieves a filtered list of corporate business directories for administrative auditing.
        /// </summary>
        /// <param name="statusFilter">Optional filter: "onboarding" or "onboarded"</param>
        /// <param name="ct">Asynchronous cancellation token</param>
        // --- GET: api/v1/admin/management/customers?statusFilter=onboarding ---
        [HttpGet("getAllBusinesses")]
        public async Task<IActionResult> GetAllBusiness(
            [FromQuery] string? statusFilter,
            CancellationToken ct
        )
        {
            var response = await _adminService.GetAdminCustomerDirectoryAsync(statusFilter, ct);

            // Returns the exact matching status code from your ServiceResponse handler (e.g., 200 or 500)
            return StatusCode(response.Code, response);
        }

        [HttpPost("add-priviledges")]
        public async Task<IActionResult> CreatePrivilege([FromBody] CreatePrivilegeDto dto, CancellationToken ct)
        {
            var response = await _roleService.CreatePrivilegeAsync(dto, ct);
            if (response.Code == 400) return BadRequest(response);
            if (response.Code == 500) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpGet("getall-priviledges")]
        public async Task<IActionResult> GetAllPrivileges(CancellationToken ct)
        {
            var response = await _roleService.GetAllPrivilegesAsync(ct);
            if (response.Code == 500) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpPost("create-role")]
        public async Task<IActionResult> ProvisionNewRole(
            [FromBody] CreateRoleDto dto,
            CancellationToken ct
        )
        {
            var response = await _roleService.CreateRoleAsync(dto, ct);
            return StatusCode(response.Code, response);
        }

        [HttpPut("update-privileges/{roleId:guid}")]
        public async Task<IActionResult> SynchRolePrivileges(
            Guid roleId,
            [FromBody] UpdateRolePrivilegesDto dto,
            CancellationToken ct
        )
        {
            var response = await _roleService.UpdateRolePrivilegesAsync(roleId, dto, ct);
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a complete flat list of all custom system security roles along with their privilege sets.
        /// </summary>
        [HttpGet("all-roles")]
        [ProducesResponseType(typeof(ServiceResponse<List<RoleDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(
            typeof(ServiceResponse<object>),
            StatusCodes.Status500InternalServerError
        )]
        public async Task<IActionResult> GetAllRoles(CancellationToken ct)
        {
            var response = await _roleService.GetAllRolesAsync(ct);

            if (response.Code == 500)
                return StatusCode(StatusCodes.Status500InternalServerError, response);

            return Ok(response);
        }

        /// <summary>
        /// Fetches full configuration details and privilege matrices for a single security role entity.
        /// </summary>
        [HttpGet("get-role-byId{id:guid}")]
        [ProducesResponseType(typeof(ServiceResponse<RoleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(
            typeof(ServiceResponse<object>),
            StatusCodes.Status500InternalServerError
        )]
        public async Task<IActionResult> GetRoleById([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _roleService.GetRoleByIdAsync(id, ct);

            if (response.Code == 404)
                return NotFound(response);

            if (response.Code == 500)
                return StatusCode(StatusCodes.Status500InternalServerError, response);

            return Ok(response);
        }
    }
}
