using AuthService.Application.DTOs.GeneralDto.AuthService.Application.DTOs;
using AuthService.Application.DTOs.TenantDto;
using AuthService.Application.Interfaces.IServices;
using AuthService.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuthService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/platform")]
    [Authorize]
    public class PlatformController(ITenantService tenantService) : ControllerBase
    {
        private readonly ITenantService _tenantService = tenantService;

        [HttpPost("tenants/verification/submit")]
        [Authorize]
        public async Task<IActionResult> SubmitVerificationDetails([FromBody] VerifyTenantDto dto)
        {
            var userId = Guid.Parse(User.FindFirst("userId")!.Value);
            var tenantClaim = User.FindFirst("tenantId")?.Value;

            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
                return StatusCode(403, GeneralResponseDto<object>.Failure(403, "Not a tenant user"));

            var roles = User.FindAll(System.Security.Claims.ClaimTypes.Role)
                            .Select(c => c.Value)
                            .ToList();

            var result = await _tenantService.SubmitTenantVerificationDetailsAsync(tenantId, dto, userId, roles);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("tenants/create")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> RegisterTenant([FromForm] RegisterTenantDto dto)
        {
            var platformUserId = Guid.Parse(User.FindFirst("userId")!.Value);

            var result = await _tenantService.RegisterTenantAsync(dto, platformUserId);

            return StatusCode(result.StatusCode, result);
        }


        [HttpPost("tenants/{tenantId:guid}/verify")]
        public async Task<IActionResult> VerifyTenant(Guid tenantId,[FromForm] VerifyTenantDto dto)
        {
            var userId = Guid.Parse(User.FindFirst("userId")!.Value);
            var tokenTenantId = User.FindFirst("tenantId")?.Value;
            var roles = User.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList();

            var result = await _tenantService.VerifyTenantAsync(
                tenantId,
                dto,
                userId,
                tokenTenantId,
                roles);

            return StatusCode(result.StatusCode, result);
        }



        // Roles: PlatformSuperAdmin, PlatformSupport, MarketplaceManager
        [HttpGet("tenants/getAll")]
        public async Task<IActionResult> GetAllTenants()
        {
            var result = await _tenantService.GetAllTenantsAsync();
            return StatusCode(result.StatusCode, result);
        }

        // Roles: PlatformSuperAdmin, PlatformSupport, MarketplaceManager
        [HttpGet("tenants/{tenantId:guid}/getById")]
        public async Task<IActionResult> GetTenantById(Guid tenantId)
        {
            var result = await _tenantService.GetTenantByIdAsync(tenantId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("tenants/{tenantId:guid}/toggle-active")]
        public async Task<IActionResult> ToggleTenantStatus(Guid tenantId)
        {
            var performedBy = Guid.Parse(User.FindFirst("userId")!.Value);
            var result = await _tenantService.ToggleTenantActiveAsync(tenantId, performedBy);
            return StatusCode(result.StatusCode, result);
        }
        
        [HttpPut("tenants/{tenantId:guid}/status")]
        public async Task<IActionResult> ChangeTenantStatus(Guid tenantId,[FromBody] ChangeTenantStatusDto dto)
        {
            var performedBy = Guid.Parse(User.FindFirst("userId")!.Value);
            var result = await _tenantService.ChangeTenantStatusAsync(tenantId, dto.StatusId, performedBy);
            return StatusCode(result.StatusCode, result);
        }


        // Roles: PlatformSuperAdmin only
        [HttpDelete("tenants/{tenantId:guid}/delete")]
        public async Task<IActionResult> DeleteTenant(Guid tenantId)
        {
            var performedBy = Guid.Parse(User.FindFirst("userId")!.Value);
            var result = await _tenantService.SoftDeleteTenantAsync(tenantId, performedBy);
            return StatusCode(result.StatusCode, result);
        }


    }

}
