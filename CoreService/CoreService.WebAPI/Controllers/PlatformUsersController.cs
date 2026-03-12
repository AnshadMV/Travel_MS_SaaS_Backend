using CoreService.Application.DTOs.PlatformUserDto;
using CoreService.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoreService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/platform/users/")]
    [Authorize]
    public class PlatformUsersController(IPlatformUserService platformUserService) : ControllerBase
    {
        private readonly IPlatformUserService _service = platformUserService;

        private Guid CurrentUserId =>
            Guid.Parse(User.FindFirst("userId")!.Value);

       [HttpGet("getAll")]
        public async Task<IActionResult> GetAllPlatformUsers()
        {
            var result = await _service.GetAllPlatformUsersAsync();
            return StatusCode(result.StatusCode, result);
        }

         [HttpGet("{userId:guid}/getById")]
        public async Task<IActionResult> GetPlatformUserById(Guid userId)
        {
            var result = await _service.GetPlatformUserByIdAsync(userId);
            return StatusCode(result.StatusCode, result);
        }

       [HttpPost("create")]
        public async Task<IActionResult> CreatePlatformUser([FromBody] CreatePlatformUserDto dto)
        {
            var result = await _service.CreatePlatformUserAsync(dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPatch("{userId:guid}/update")]
        public async Task<IActionResult> UpdatePlatformUser(Guid userId, [FromBody] UpdatePlatformUserDto dto)
        {
            var result = await _service.UpdatePlatformUserAsync(userId, dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{userId:guid}/toggle-active")]
        public async Task<IActionResult> TogglePlatformUser(Guid userId)
        {
            var result = await _service.TogglePlatformUserActiveAsync(userId, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{userId:guid}/delete")]
        public async Task<IActionResult> DeletePlatformUser(Guid userId)
        {
            var result = await _service.DeletePlatformUserAsync(userId, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }
    }
}