namespace TenantService.WebAPI.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using TenantService.Application.DTOs.PackageDto;
    using TenantService.Application.Interfaces.IServices;
    [ApiController]
    [Route("api/packages")]
    public class PackageController(IPackageService svc) : ControllerBase
    {
        private Guid TenantId => Guid.Parse(User.FindFirst("tenantId")!.Value);
        private Guid UserId => Guid.Parse(User.FindFirst("userId")!.Value);

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAll()
            => StatusCode((await svc.GetAllAsync(TenantId)).StatusCode, await svc.GetAllAsync(TenantId));

        [HttpGet("{id:guid}/getById")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var r = await svc.GetByIdAsync(TenantId, id);
            return StatusCode(r.StatusCode, r);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreatePackageDto dto)
        {
            var r = await svc.CreateAsync(TenantId, dto, UserId);
            return StatusCode(r.StatusCode, r);
        }

        [HttpPut("{id:guid}/update")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePackageDto dto)
        {
            var r = await svc.UpdateAsync(TenantId, id, dto, UserId);
            return StatusCode(r.StatusCode, r);
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] byte statusId)
        {
            var r = await svc.UpdateStatusAsync(TenantId, id, statusId, UserId);
            return StatusCode(r.StatusCode, r);
        }

        [HttpDelete("{id:guid}/delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var r = await svc.DeleteAsync(TenantId, id, UserId);
            return StatusCode(r.StatusCode, r);
        }
    }
}