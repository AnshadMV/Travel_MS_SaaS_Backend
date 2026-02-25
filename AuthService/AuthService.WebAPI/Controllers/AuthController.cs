using AuthService.Application.DTOs.AuthDto;
using AuthService.Application.DTOs.TenantDto;
using AuthService.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(IAuthService service, IOAuthService oauthService) : ControllerBase
    {
        private readonly IAuthService _service = service;
        private readonly IOAuthService _oauthService = oauthService;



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
        [HttpGet("oauth/google")]
        [AllowAnonymous]
        public IActionResult GoogleLogin()
        {
            var url = _oauthService.GetGoogleAuthUrl();
            return Ok(new { redirectUrl = url });
        }
        [HttpGet("oauth/google/callback")]
        [AllowAnonymous]
        public async Task<IActionResult> GoogleCallback([FromQuery] string code)
        {
            if (string.IsNullOrEmpty(code))
                return BadRequest(new { message = "Authorization code is missing" });

            var result = await _oauthService.GoogleCallbackAsync(code);
            return StatusCode(result.StatusCode, result);
        }
    }

}
