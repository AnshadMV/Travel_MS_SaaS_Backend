using AuthService.Application.DTOs.DefaultRolePermissionDto;
using AuthService.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/platform/default-permissions/")]
    [Authorize]
    public class DefaultRolePermissionController(
        IDefaultRolePermissionService service) : ControllerBase
    {
        private readonly IDefaultRolePermissionService _service = service;

        private Guid CurrentUserId =>
            Guid.Parse(User.FindFirst("userId")!.Value);

      
        [HttpGet]
        [Route("getAll")]
        public async Task<IActionResult> GetAllDefaults()
        {
            var result = await _service.GetAllDefaultsAsync();
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        [Route("Add")]

        public async Task<IActionResult> AddDefaultPermissions(
            [FromBody] AddDefaultPermissionDto dto)
        {
            var result = await _service.AddDefaultPermissionsAsync(dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

       [HttpDelete]
        [Route("remove")]

        public async Task<IActionResult> RemoveDefaultPermissions(
            [FromBody] RemoveDefaultPermissionDto dto)
        {
            var result = await _service.RemoveDefaultPermissionsAsync(dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }
    }
}