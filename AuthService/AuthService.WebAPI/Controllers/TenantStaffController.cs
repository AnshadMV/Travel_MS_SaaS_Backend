using AuthService.Application.DTOs.StaffDto;
using AuthService.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/tenant/staff")]
    [Authorize]
    public class TenantStaffController(IStaffService staffService) : ControllerBase
    {
        private readonly IStaffService _staffService = staffService;

        // TenantId always comes from JWT — never from the route/body
        // This enforces tenant isolation: a TenantAdmin can only manage their own tenant
        private Guid CurrentUserId =>
            Guid.Parse(User.FindFirst("userId")!.Value);

        private Guid CurrentTenantId =>
            Guid.Parse(User.FindFirst("tenantId")!.Value);

        // ── POST /api/tenant/staff/guides ─────────────────────────
        // Roles: TenantAdmin
        [HttpPost("guides")]
        public async Task<IActionResult> CreateGuide([FromBody] CreateGuideDto dto)
        {
            var result = await _staffService.CreateGuideAsync(
                CurrentTenantId, dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        // ── POST /api/tenant/staff/travelers ──────────────────────
        // Roles: TenantAdmin
        [HttpPost("travelers")]
        public async Task<IActionResult> CreateTraveler([FromBody] CreateTravelerDto dto)
        {
            var result = await _staffService.CreateTravelerAsync(
                CurrentTenantId, dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        // ── GET /api/tenant/staff/guides ──────────────────────────
        // Roles: TenantAdmin
        [HttpGet("guides")]
        public async Task<IActionResult> GetGuides()
        {
            var result = await _staffService.GetGuidesAsync(CurrentTenantId);
            return StatusCode(result.StatusCode, result);
        }

        // ── GET /api/tenant/staff/travelers ───────────────────────
        // Roles: TenantAdmin
        [HttpGet("travelers")]
        public async Task<IActionResult> GetTravelers()
        {
            var result = await _staffService.GetTravelersAsync(CurrentTenantId);
            return StatusCode(result.StatusCode, result);
        }

        // ── GET /api/tenant/staff/{userId} ────────────────────────
        // Roles: TenantAdmin
        [HttpGet("{userId:guid}")]
        public async Task<IActionResult> GetStaffById(Guid userId)
        {
            var result = await _staffService.GetStaffByIdAsync(CurrentTenantId, userId);
            return StatusCode(result.StatusCode, result);
        }

        // ── PATCH /api/tenant/staff/{userId} ──────────────────────
        // Roles: TenantAdmin
        [HttpPatch("{userId:guid}")]
        public async Task<IActionResult> UpdateStaff(Guid userId, [FromBody] UpdateStaffDto dto)
        {
            var result = await _staffService.UpdateStaffAsync(
                CurrentTenantId, userId, dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        // ── DELETE /api/tenant/staff/{userId} ─────────────────────
        // Roles: TenantAdmin
        [HttpDelete("{userId:guid}")]
        public async Task<IActionResult> DeleteStaff(Guid userId)
        {
            var result = await _staffService.DeleteStaffAsync(
                CurrentTenantId, userId, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        // ── PUT /api/tenant/staff/{userId}/toggle-active ──────────
        // Roles: TenantAdmin
        [HttpPut("{userId:guid}/toggle-active")]
        public async Task<IActionResult> ToggleStaffActive(Guid userId)
        {
            var result = await _staffService.ToggleStaffActiveAsync(
                CurrentTenantId, userId, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }
    }
}