namespace TenantService.WebAPI.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using TenantService.Application.DTOs.PaymentDto;
    using TenantService.Application.Interfaces.IServices;
    [ApiController]
    [Route("api/finance/payments")]
    public class PaymentController(IPaymentService svc) : ControllerBase
    {
        private Guid TenantId => Guid.Parse(User.FindFirst("tenantId")!.Value);
        private Guid UserId => Guid.Parse(User.FindFirst("userId")!.Value);

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAll() { var r = await svc.GetAllAsync(TenantId); return StatusCode(r.StatusCode, r); }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreatePaymentDto dto) { var r = await svc.CreateAsync(TenantId, dto, UserId); return StatusCode(r.StatusCode, r); }

        [HttpGet("vendors/getAll")]
        public async Task<IActionResult> GetVendorPayments() { var r = await svc.GetVendorPaymentsAsync(TenantId); return StatusCode(r.StatusCode, r); }

        [HttpPost("vendors/create")]
        public async Task<IActionResult> CreateVendorPayment([FromBody] CreateVendorPaymentDto dto) { var r = await svc.CreateVendorPaymentAsync(TenantId, dto, UserId); return StatusCode(r.StatusCode, r); }
    }
}
