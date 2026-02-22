// File: AuthService.WebAPI/Controllers/PlatformUsersController.cs
using AuthService.Application.DTOs.PlatformUserDto;
using AuthService.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/platform/users")]
    [Authorize]
    public class PlatformUsersController(IPlatformUserService platformUserService) : ControllerBase
    {
        private readonly IPlatformUserService _service = platformUserService;

        private Guid CurrentUserId =>
            Guid.Parse(User.FindFirst("userId")!.Value);

        // ── GET /api/platform/users ───────────────────────────────
        // Roles: PlatformSuperAdmin
        [HttpGet]
        public async Task<IActionResult> GetAllPlatformUsers()
        {
            var result = await _service.GetAllPlatformUsersAsync();
            return StatusCode(result.StatusCode, result);
        }

        // ── GET /api/platform/users/{userId} ─────────────────────
        // Roles: PlatformSuperAdmin
        [HttpGet("{userId:guid}")]
        public async Task<IActionResult> GetPlatformUserById(Guid userId)
        {
            var result = await _service.GetPlatformUserByIdAsync(userId);
            return StatusCode(result.StatusCode, result);
        }

        // ── POST /api/platform/users ──────────────────────────────
        // Roles: PlatformSuperAdmin
        [HttpPost]
        public async Task<IActionResult> CreatePlatformUser([FromBody] CreatePlatformUserDto dto)
        {
            var result = await _service.CreatePlatformUserAsync(dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        // ── PATCH /api/platform/users/{userId} ────────────────────
        // Roles: PlatformSuperAdmin
        [HttpPatch("{userId:guid}")]
        public async Task<IActionResult> UpdatePlatformUser(Guid userId, [FromBody] UpdatePlatformUserDto dto)
        {
            var result = await _service.UpdatePlatformUserAsync(userId, dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        // ── PUT /api/platform/users/{userId}/toggle-active ────────
        // Roles: PlatformSuperAdmin
        [HttpPut("{userId:guid}/toggle-active")]
        public async Task<IActionResult> TogglePlatformUser(Guid userId)
        {
            var result = await _service.TogglePlatformUserActiveAsync(userId, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        // ── DELETE /api/platform/users/{userId} ───────────────────
        // Roles: PlatformSuperAdmin
        [HttpDelete("{userId:guid}")]
        public async Task<IActionResult> DeletePlatformUser(Guid userId)
        {
            var result = await _service.DeletePlatformUserAsync(userId, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }
    }
}