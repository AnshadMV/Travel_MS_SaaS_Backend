// ================================================================
// File: AuthService.WebAPI/Controllers/DefaultRolePermissionController.cs
// ================================================================
using AuthService.Application.DTOs.DefaultRolePermissionDto;
using AuthService.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/platform/default-permissions")]
    [Authorize]
    public class DefaultRolePermissionController(
        IDefaultRolePermissionService service) : ControllerBase
    {
        private readonly IDefaultRolePermissionService _service = service;

        private Guid CurrentUserId =>
            Guid.Parse(User.FindFirst("userId")!.Value);

        // ── GET /api/platform/default-permissions ─────────────────
        // See current default permissions grouped by role
        // Roles: PlatformSuperAdmin
        [HttpGet]
        public async Task<IActionResult> GetAllDefaults()
        {
            var result = await _service.GetAllDefaultsAsync();
            return StatusCode(result.StatusCode, result);
        }

        // ── POST /api/platform/default-permissions ────────────────
        // Add permissions to the default list for a role
        // Roles: PlatformSuperAdmin
        // Body: { "roleName": "TenantAdmin", "permissionIds": ["guid1"] }
        [HttpPost]
        public async Task<IActionResult> AddDefaultPermissions(
            [FromBody] AddDefaultPermissionDto dto)
        {
            var result = await _service.AddDefaultPermissionsAsync(dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        // ── DELETE /api/platform/default-permissions ──────────────
        // Remove permissions from the default list for a role
        // Roles: PlatformSuperAdmin
        // Body: { "roleName": "TenantAdmin", "permissionIds": ["guid1"] }
        [HttpDelete]
        public async Task<IActionResult> RemoveDefaultPermissions(
            [FromBody] RemoveDefaultPermissionDto dto)
        {
            var result = await _service.RemoveDefaultPermissionsAsync(dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }
    }
}