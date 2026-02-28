using CoreService.Application.DTOs.AuditDto;
using CoreService.Application.Interfaces.IRepositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoreService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/platform/audit")]
    [Authorize]
    public class AuditController(IAuditRepository auditRepository) : ControllerBase
    {
        private readonly IAuditRepository _auditRepository = auditRepository;

        // ── GET /api/platform/audit/global ───────────────────────
        // Roles: PlatformSuperAdmin
        // Query: ?tenantId=&userId=&entityName=&actionName=&from=&to=&page=1&pageSize=20
        [HttpGet("global")]
        public async Task<IActionResult> GetGlobalAuditLogs([FromQuery] GlobalAuditFilterDto filter)
        {
            var result = await _auditRepository.GetGlobalAuditLogsAsync(filter);
            return Ok(result);
        }

        // ── GET /api/platform/audit/logins ───────────────────────
        // Roles: PlatformSuperAdmin
        // Query: ?userId=&tenantId=&status=Success&from=&to=&page=1&pageSize=20
        [HttpGet("logins")]
        public async Task<IActionResult> GetLoginAuditLogs([FromQuery] LoginAuditFilterDto filter)
        {
            var result = await _auditRepository.GetLoginAuditLogsAsync(filter);
            return Ok(result);
        }
    }
}