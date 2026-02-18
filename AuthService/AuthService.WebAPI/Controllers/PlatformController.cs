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


        [HttpPost("tenants")]
        //[Authorize(Roles = "PlatformSuperAdmin")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> RegisterTenant([FromForm] RegisterTenantDto dto)
        {
            var platformUserId = Guid.Parse(User.FindFirst("userId")!.Value);

            var result = await _tenantService.RegisterTenantAsync(dto, platformUserId);

            return StatusCode(result.StatusCode, result);
        }


        [HttpPost("tenants/{tenantId:guid}/verify")]
        public async Task<IActionResult> VerifyTenant(
    Guid tenantId,
    [FromForm] VerifyTenantDto dto)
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


    }

}
