
using AuthService.Application.DTOs.RolePermissionDto;
using AuthService.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/platform/tenants/{tenantId:guid}/roles")]
    [Authorize]
    public class RolePermissionController(IRolePermissionService service) : ControllerBase
    {
        private readonly IRolePermissionService _service = service;

        private Guid CurrentUserId =>
            Guid.Parse(User.FindFirst("userId")!.Value);

        // ── GET /api/platform/tenants/{tenantId}/roles ────────────
        // Shows all roles of a tenant with permission counts
        // Roles: PlatformSuperAdmin
        [HttpGet("getAll")]
        public async Task<IActionResult> GetTenantRoles(Guid tenantId)
        {
            var result = await _service.GetTenantRolesAsync(tenantId);
            return StatusCode(result.StatusCode, result);
        }

        // ── GET /api/platform/tenants/{tenantId}/roles/{roleId}/permissions
        // Shows assigned + available permissions for this role (checklist)
        // Roles: PlatformSuperAdmin
        [HttpGet("{roleId:guid}/permissions/getByRole")]
        public async Task<IActionResult> GetRolePermissions(Guid tenantId, Guid roleId)
        {
            var result = await _service.GetRolePermissionsAsync(tenantId, roleId);
            return StatusCode(result.StatusCode, result);
        }

         [HttpPost("{roleId:guid}/permissions/assign")]
        public async Task<IActionResult> AssignPermissionsToRole(
            Guid tenantId,
            Guid roleId,
            [FromBody] AssignPermissionsDto dto)
        {
            var result = await _service.AssignPermissionsAsync(
                tenantId, roleId, dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

       [HttpDelete("{roleId:guid}/permissions/delete")]
        public async Task<IActionResult> RevokePermissionsFromRole(
            Guid tenantId,
            Guid roleId,
            [FromBody] RevokePermissionsDto dto)
        {
            var result = await _service.RevokePermissionsAsync(
                tenantId, roleId, dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("permissions/global-assign")]
        public async Task<IActionResult> GlobalAssignPermission(string permissionCode,[FromBody] GlobalAssignDto dto)
        {
            var result = await _service.GlobalAssignPermissionAsync(
                 dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("permissions/global-revoke")]
        public async Task<IActionResult> GlobalRevokePermission(
    [FromBody] GlobalRevokeDto dto)
        {
            var result = await _service.GlobalRevokePermissionAsync(dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

    }
}