namespace TenantService.WebAPI.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using TenantService.Application.DTOs.EmployeeDto;
    using TenantService.Application.Interfaces.IServices;
    [ApiController]
    [Route("api/employees")]
    public class EmployeeController(IEmployeeService svc) : ControllerBase
    {
        private Guid TenantId => Guid.Parse(User.FindFirst("tenantId")!.Value);
        private Guid UserId => Guid.Parse(User.FindFirst("userId")!.Value);

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAll() { var r = await svc.GetAllAsync(TenantId); return StatusCode(r.StatusCode, r); }

        [HttpGet("{id:guid}/getById")]
        public async Task<IActionResult> GetById(Guid id) { var r = await svc.GetByIdAsync(TenantId, id); return StatusCode(r.StatusCode, r); }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto) { var r = await svc.CreateAsync(TenantId, dto, UserId); return StatusCode(r.StatusCode, r); }

        [HttpPut("{id:guid}/update")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEmployeeDto dto) { var r = await svc.UpdateAsync(TenantId, id, dto, UserId); return StatusCode(r.StatusCode, r); }

        [HttpPatch("{id:guid}/toggle")]
        public async Task<IActionResult> Toggle(Guid id) { var r = await svc.ToggleActiveAsync(TenantId, id, UserId); return StatusCode(r.StatusCode, r); }

        [HttpDelete("{id:guid}/delete")]
        public async Task<IActionResult> Delete(Guid id) { var r = await svc.DeleteAsync(TenantId, id, UserId); return StatusCode(r.StatusCode, r); }

        // ── Attendance ──────────────────────────────────────────────
        [HttpPost("attendance/mark")]
        public async Task<IActionResult> MarkAttendance([FromBody] MarkAttendanceDto dto)
        {
            var r = await svc.MarkAttendanceAsync(TenantId, dto, UserId);
            return StatusCode(r.StatusCode, r);
        }

        [HttpGet("{id:guid}/attendance")]
        public async Task<IActionResult> GetAttendance(Guid id, [FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var r = await svc.GetAttendanceAsync(TenantId, id, from, to);
            return StatusCode(r.StatusCode, r);
        }

        // ── Payroll ─────────────────────────────────────────────────
        [HttpPost("payroll/create")]
        public async Task<IActionResult> CreatePayroll([FromBody] CreatePayrollDto dto)
        {
            var r = await svc.CreatePayrollAsync(TenantId, dto, UserId);
            return StatusCode(r.StatusCode, r);
        }

        [HttpGet("payroll")]
        public async Task<IActionResult> GetPayrolls([FromQuery] short year, [FromQuery] byte? month)
        {
            var r = await svc.GetPayrollsAsync(TenantId, year, month);
            return StatusCode(r.StatusCode, r);
        }

        [HttpPatch("payroll/{payrollId:guid}/markPaid")]
        public async Task<IActionResult> MarkPaid(Guid payrollId)
        {
            var r = await svc.MarkPayrollPaidAsync(TenantId, payrollId, UserId);
            return StatusCode(r.StatusCode, r);
        }
    }
}