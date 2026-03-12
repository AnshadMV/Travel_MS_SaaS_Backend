using Microsoft.AspNetCore.Mvc;
using TenantService.Application.DTOs.VendorDto;
using TenantService.Application.Interfaces.IServices;

namespace TenantService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/vendors")]
    public class VendorController(IVendorService svc) : ControllerBase
    {
        private Guid TenantId => Guid.Parse(User.FindFirst("tenantId")!.Value);
        private Guid UserId => Guid.Parse(User.FindFirst("userId")!.Value);

        // ── Vendors ────────────────────────────────────────────────
        [HttpGet("getAll")]
        public async Task<IActionResult> GetAll()
        {
            var r = await svc.GetAllAsync(TenantId);
            return StatusCode(r.StatusCode, r);
        }

        [HttpGet("{id:guid}/getById")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var r = await svc.GetByIdAsync(TenantId, id);
            return StatusCode(r.StatusCode, r);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateVendorDto dto)
        {
            var r = await svc.CreateAsync(TenantId, dto, UserId);
            return StatusCode(r.StatusCode, r);
        }

        [HttpPut("{id:guid}/update")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateVendorDto dto)
        {
            var r = await svc.UpdateAsync(TenantId, id, dto, UserId);
            return StatusCode(r.StatusCode, r);
        }

        [HttpPatch("{id:guid}/toggle")]
        public async Task<IActionResult> Toggle(Guid id)
        {
            var r = await svc.ToggleActiveAsync(TenantId, id, UserId);
            return StatusCode(r.StatusCode, r);
        }

        [HttpDelete("{id:guid}/delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var r = await svc.DeleteAsync(TenantId, id, UserId);
            return StatusCode(r.StatusCode, r);
        }

        // ── Inventory ──────────────────────────────────────────────
        [HttpGet("inventory/getAll")]
        public async Task<IActionResult> GetInventory()
        {
            var r = await svc.GetInventoryAsync(TenantId);
            return StatusCode(r.StatusCode, r);
        }

        [HttpPost("inventory/create")]
        public async Task<IActionResult> CreateInventoryItem([FromBody] CreateInventoryItemDto dto)
        {
            var r = await svc.CreateInventoryItemAsync(TenantId, dto, UserId);
            return StatusCode(r.StatusCode, r);
        }

        [HttpDelete("inventory/{itemId:guid}/delete")]
        public async Task<IActionResult> DeleteInventoryItem(Guid itemId)
        {
            var r = await svc.DeleteInventoryItemAsync(TenantId, itemId, UserId);
            return StatusCode(r.StatusCode, r);
        }
    }
}
