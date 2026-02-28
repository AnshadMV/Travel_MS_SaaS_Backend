using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using CoreService.Application.DTOs.StaffDto;
using CoreService.Application.DTOs.TenantDto;
using CoreService.Application.Interfaces.IServices;
using CoreService.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoreService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/tenant/staff")]
    [Authorize]
    public class TenantStaffController(IStaffService staffService) : ControllerBase
    {
        private readonly IStaffService _staffService = staffService;

        private Guid CurrentUserId =>
            Guid.Parse(User.FindFirst("userId")!.Value);

        private Guid CurrentTenantId =>
            Guid.Parse(User.FindFirst("tenantId")!.Value);

        
        [HttpPost("guides/create")]
        public async Task<IActionResult> CreateGuide([FromBody] CreateGuideDto dto)
        {
            var result = await _staffService.CreateGuideAsync(
                CurrentTenantId, dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("travelers/create")]
        public async Task<IActionResult> CreateTraveler([FromBody] CreateTravelerDto dto)
        {
            var result = await _staffService.CreateTravelerAsync(
                CurrentTenantId, dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

         [HttpGet("guides/getAll")]
        public async Task<IActionResult> GetGuides()
        {
            var result = await _staffService.GetGuidesAsync(CurrentTenantId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("travelers/getAll")]
        public async Task<IActionResult> GetTravelers()
        {
            var result = await _staffService.GetTravelersAsync(CurrentTenantId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{userId:guid}/staff/getbyId")]
        public async Task<IActionResult> GetStaffById(Guid userId)
        {
            var result = await _staffService.GetStaffByIdAsync(CurrentTenantId, userId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPatch("{userId:guid}/staff/update")]
        public async Task<IActionResult> UpdateStaff(Guid userId, [FromBody] UpdateStaffDto dto)
        {
            var result = await _staffService.UpdateStaffAsync(
                CurrentTenantId, userId, dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{userId:guid}/staff/delete")]
        public async Task<IActionResult> DeleteStaff(Guid userId)
        {
            var result = await _staffService.DeleteStaffAsync(
                CurrentTenantId, userId, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{userId:guid}/toggle-active")]
        public async Task<IActionResult> ToggleStaffActive(Guid userId)
        {
            var result = await _staffService.ToggleStaffActiveAsync(
                CurrentTenantId, userId, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }
    }
}