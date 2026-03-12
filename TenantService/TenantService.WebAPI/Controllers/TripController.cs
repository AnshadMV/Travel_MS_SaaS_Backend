namespace TenantService.WebAPI.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using TenantService.Application.DTOs.TripDto;
    using TenantService.Application.Interfaces.IServices;
    [ApiController]
    [Route("api/trips")]
    public class TripController(ITripService svc) : ControllerBase
    {
        private Guid TenantId => Guid.Parse(User.FindFirst("tenantId")!.Value);
        private Guid UserId => Guid.Parse(User.FindFirst("userId")!.Value);

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAll() { var r = await svc.GetAllAsync(TenantId); return StatusCode(r.StatusCode, r); }

        [HttpGet("{id:guid}/getById")]
        public async Task<IActionResult> GetById(Guid id) { var r = await svc.GetByIdAsync(TenantId, id); return StatusCode(r.StatusCode, r); }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateTripDto dto) { var r = await svc.CreateAsync(TenantId, dto, UserId); return StatusCode(r.StatusCode, r); }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] byte statusId) { var r = await svc.UpdateStatusAsync(TenantId, id, statusId, UserId); return StatusCode(r.StatusCode, r); }

        [HttpDelete("{id:guid}/delete")]
        public async Task<IActionResult> Delete(Guid id) { var r = await svc.DeleteAsync(TenantId, id, UserId); return StatusCode(r.StatusCode, r); }

        [HttpPost("{id:guid}/travelers/add")]
        public async Task<IActionResult> AddTraveler(Guid id, [FromBody] AddTripTravelerDto dto) { var r = await svc.AddTravelerAsync(TenantId, id, dto, UserId); return StatusCode(r.StatusCode, r); }

        [HttpDelete("{id:guid}/travelers/{travelerId:guid}/remove")]
        public async Task<IActionResult> RemoveTraveler(Guid id, Guid travelerId) { var r = await svc.RemoveTravelerAsync(TenantId, id, travelerId, UserId); return StatusCode(r.StatusCode, r); }

        [HttpPost("{id:guid}/employees/add")]
        public async Task<IActionResult> AddEmployee(Guid id, [FromBody] AddTripEmployeeDto dto) { var r = await svc.AddEmployeeAsync(TenantId, id, dto, UserId); return StatusCode(r.StatusCode, r); }

        [HttpDelete("{id:guid}/employees/{employeeId:guid}/remove")]
        public async Task<IActionResult> RemoveEmployee(Guid id, Guid employeeId) { var r = await svc.RemoveEmployeeAsync(TenantId, id, employeeId, UserId); return StatusCode(r.StatusCode, r); }

        [HttpPost("{id:guid}/assignments/add")]
        public async Task<IActionResult> AddAssignment(Guid id, [FromBody] AddTripAssignmentDto dto) { var r = await svc.AddAssignmentAsync(TenantId, id, dto, UserId); return StatusCode(r.StatusCode, r); }

        [HttpPost("{id:guid}/timeline/add")]
        public async Task<IActionResult> AddTimeline(Guid id, [FromBody] AddTimelineEventDto dto) { var r = await svc.AddTimelineEventAsync(TenantId, id, dto, UserId); return StatusCode(r.StatusCode, r); }
    }
}
