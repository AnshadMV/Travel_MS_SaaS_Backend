namespace TenantService.WebAPI.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using TenantService.Application.DTOs.InvoiceDto;
    using TenantService.Application.Interfaces.IServices;
    [ApiController]
    [Route("api/finance/invoices")]
    public class InvoiceController(IInvoiceService svc) : ControllerBase
    {
        private Guid TenantId => Guid.Parse(User.FindFirst("tenantId")!.Value);
        private Guid UserId => Guid.Parse(User.FindFirst("userId")!.Value);

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAll() { var r = await svc.GetAllAsync(TenantId); return StatusCode(r.StatusCode, r); }

        [HttpGet("{id:guid}/getById")]
        public async Task<IActionResult> GetById(Guid id) { var r = await svc.GetByIdAsync(TenantId, id); return StatusCode(r.StatusCode, r); }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateInvoiceDto dto) { var r = await svc.CreateAsync(TenantId, dto, UserId); return StatusCode(r.StatusCode, r); }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] byte statusId) { var r = await svc.UpdateStatusAsync(TenantId, id, statusId, UserId); return StatusCode(r.StatusCode, r); }

        [HttpDelete("{id:guid}/delete")]
        public async Task<IActionResult> Delete(Guid id) { var r = await svc.DeleteAsync(TenantId, id, UserId); return StatusCode(r.StatusCode, r); }
    }
}
