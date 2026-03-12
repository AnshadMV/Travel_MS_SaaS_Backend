using Microsoft.AspNetCore.Mvc;
using TenantService.Application.DTOs.TravelerDto;
using TenantService.Application.Interfaces.IServices;

namespace TenantService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/travelers")]
    public class TravelerController(ITravelerService svc) : ControllerBase
    {
        private Guid TenantId => Guid.Parse(User.FindFirst("tenantId")!.Value);
        private Guid UserId => Guid.Parse(User.FindFirst("userId")!.Value);

        // ── Travelers ──────────────────────────────────────────────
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
        public async Task<IActionResult> Create([FromBody] CreateTravelerDto dto)
        {
            var r = await svc.CreateAsync(TenantId, dto, UserId);
            return StatusCode(r.StatusCode, r);
        }

        [HttpPut("{id:guid}/update")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTravelerDto dto)
        {
            var r = await svc.UpdateAsync(TenantId, id, dto, UserId);
            return StatusCode(r.StatusCode, r);
        }

        [HttpDelete("{id:guid}/delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var r = await svc.DeleteAsync(TenantId, id, UserId);
            return StatusCode(r.StatusCode, r);
        }

        // ── Documents ──────────────────────────────────────────────
        [HttpPost("{id:guid}/documents/add")]
        public async Task<IActionResult> AddDocument(Guid id, [FromBody] AddTravelerDocumentDto dto)
        {
            var r = await svc.AddDocumentAsync(TenantId, id, dto, UserId);
            return StatusCode(r.StatusCode, r);
        }

        [HttpDelete("{id:guid}/documents/{documentId:guid}/remove")]
        public async Task<IActionResult> RemoveDocument(Guid id, Guid documentId)
        {
            var r = await svc.RemoveDocumentAsync(TenantId, documentId, UserId);
            return StatusCode(r.StatusCode, r);
        }
    }
}
