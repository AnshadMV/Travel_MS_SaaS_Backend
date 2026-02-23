// ================================================================
// File: AuthService.WebAPI/Controllers/PermissionController.cs
// ================================================================
using AuthService.Application.DTOs.Permission;
using AuthService.Application.DTOs.PermissionDto;
using AuthService.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/platform/permissions")]
    [Authorize]
    public class PermissionController(IPermissionService permissionService) : ControllerBase
    {
        private readonly IPermissionService _service = permissionService;

        private Guid CurrentUserId =>
            Guid.Parse(User.FindFirst("userId")!.Value);

        // ── GET /api/platform/permissions ────────────────────────
        // Roles: PlatformSuperAdmin
        [HttpGet]
        public async Task<IActionResult> GetAllPermissions()
        {
            var result = await _service.GetAllPermissionsAsync();
            return StatusCode(result.StatusCode, result);
        }

        // ── GET /api/platform/permissions/{id} ───────────────────
        // Roles: PlatformSuperAdmin
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetPermissionById(Guid id)
        {
            var result = await _service.GetPermissionByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        // ── POST /api/platform/permissions ───────────────────────
        // Roles: PlatformSuperAdmin
        [HttpPost]
        public async Task<IActionResult> CreatePermission([FromBody] CreatePermissionDto dto)
        {
            var result = await _service.CreatePermissionAsync(dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        // ── PATCH /api/platform/permissions/{id} ─────────────────
        // Roles: PlatformSuperAdmin
        [HttpPatch("{id:guid}")]
        public async Task<IActionResult> UpdatePermission(Guid id, [FromBody] UpdatePermissionDto dto)
        {
            var result = await _service.UpdatePermissionAsync(id, dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        // ── DELETE /api/platform/permissions/{id} ────────────────
        // Roles: PlatformSuperAdmin
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeletePermission(Guid id)
        {
            var result = await _service.DeletePermissionAsync(id, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        // ── PUT /api/platform/permissions/{id}/toggle ─────────────
        // Roles: PlatformSuperAdmin
        [HttpPut("{id:guid}/toggle")]
        public async Task<IActionResult> TogglePermission(Guid id)
        {
            var result = await _service.TogglePermissionAsync(id, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }
    }
}