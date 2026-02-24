using AuthService.Application.DTOs.Permission;
using AuthService.Application.DTOs.PermissionDto;
using AuthService.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/platform/permissions/")]
    [Authorize]
    public class PermissionController(IPermissionService permissionService) : ControllerBase
    {
        private readonly IPermissionService _service = permissionService;

        private Guid CurrentUserId =>
            Guid.Parse(User.FindFirst("userId")!.Value);

      
        [HttpGet]
        [Route("getAll")]
        public async Task<IActionResult> GetAllPermissions()
        {
            var result = await _service.GetAllPermissionsAsync();
            return StatusCode(result.StatusCode, result);
        }

       
        [HttpGet("{id:guid}/getAllbyId")]
        public async Task<IActionResult> GetPermissionById(Guid id)
        {
            var result = await _service.GetPermissionByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

  
        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreatePermission([FromBody] CreatePermissionDto dto)
        {
            var result = await _service.CreatePermissionAsync(dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }


        [HttpPatch("{id:guid}/update")]

        public async Task<IActionResult> UpdatePermission(Guid id, [FromBody] UpdatePermissionDto dto)
        {
            var result = await _service.UpdatePermissionAsync(id, dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id:guid}/delete")]

        public async Task<IActionResult> DeletePermission(Guid id)
        {
            var result = await _service.DeletePermissionAsync(id, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        
        [HttpPut("{id:guid}/toggle")]

        public async Task<IActionResult> TogglePermission(Guid id)
        {
            var result = await _service.TogglePermissionAsync(id, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }
    }
}