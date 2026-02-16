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

       

    }

}
