using AuthService.Application.DTOs.AuthDto;
using AuthService.Application.DTOs.TenantDto;
using AuthService.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(IAuthService service) : ControllerBase
    {
        private readonly IAuthService _service = service;



        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var response = await _service.LoginAsync(request);
            return StatusCode(response.StatusCode, response);
        }
        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh([FromBody][FromForm] RefreshRequestDto request)
        {
            var response = await _service.RefreshAsync(request);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromBody] RefreshRequestDto request)
        {
            var response = await _service.LogoutAsync(request);
            return StatusCode(response.StatusCode, response);
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var userId = Guid.Parse(User.FindFirst("userId")!.Value);
            var tenantClaim = User.FindFirst("tenantId")?.Value;

            Guid? tenantId = string.IsNullOrEmpty(tenantClaim)
                ? null
                : Guid.Parse(tenantClaim);

            var response = await _service.GetMeAsync(userId, tenantId);

            return StatusCode(response.StatusCode, response);
        }


    }

}
