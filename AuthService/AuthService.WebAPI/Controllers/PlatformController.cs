using AuthService.Application.DTOs.TenantDto;
using AuthService.Application.Interfaces.IServices;
using AuthService.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.WebAPI.Controllers
{
    [Authorize(Roles = "PlatformSuperAdmin")]
    [ApiController]
    [Route("api/platform")]
    public class PlatformController(ITenantService tenantService) : ControllerBase
    {
        private readonly ITenantService _tenantService = tenantService;


        [HttpPost("tenants")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> RegisterTenant([FromForm] RegisterTenantDto dto)
        {
            var platformUserId = Guid.Parse(User.FindFirst("userId")!.Value);

            var result = await _tenantService.RegisterTenantAsync(dto, platformUserId);

            return StatusCode(result.StatusCode, result);
        }
    }

}
