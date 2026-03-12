namespace TenantService.Application.Services
{
    using TenantService.Application.DTOs.Common;
    using TenantService.Application.DTOs.PaymentDto;
    using TenantService.Application.Interfaces.IRepositories;
    using TenantService.Application.Interfaces.IServices;
    public class PaymentService(IPaymentRepository repository) : IPaymentService
    {
        private readonly IPaymentRepository _repo = repository;

        public async Task<GeneralResponseDto<List<PaymentListDto>>> GetAllAsync(Guid tenantId)
        {
            var data = await _repo.GetAllAsync(tenantId);
            return GeneralResponseDto<List<PaymentListDto>>.Ok(200, "Payments fetched", data);
        }

        public async Task<GeneralResponseDto<string>> CreateAsync(Guid tenantId, CreatePaymentDto dto, Guid createdBy)
        {
            var id = await _repo.CreateAsync(tenantId, dto, createdBy);
            return GeneralResponseDto<string>.Ok(201, "Payment recorded", id.ToString());
        }

        public async Task<GeneralResponseDto<List<VendorPaymentDto>>> GetVendorPaymentsAsync(Guid tenantId)
        {
            var data = await _repo.GetVendorPaymentsAsync(tenantId);
            return GeneralResponseDto<List<VendorPaymentDto>>.Ok(200, "Vendor payments fetched", data);
        }

        public async Task<GeneralResponseDto<string>> CreateVendorPaymentAsync(Guid tenantId, CreateVendorPaymentDto dto, Guid createdBy)
        {
            var id = await _repo.CreateVendorPaymentAsync(tenantId, dto, createdBy);
            return GeneralResponseDto<string>.Ok(201, "Vendor payment recorded", id.ToString());
        }
    }
}