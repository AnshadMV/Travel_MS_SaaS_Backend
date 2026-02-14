using AuthService.Application.DTOs;
using AuthService.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        

        [HttpPost("login")]

        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            return Ok(await _service.LoginAsync(request));
        }


    }

}
