namespace TenantService.Application.Services
{
    using TenantService.Application.DTOs.Common;
    using TenantService.Application.DTOs.InvoiceDto;
    using TenantService.Application.Interfaces.IRepositories;
    using TenantService.Application.Interfaces.IServices;
    public class InvoiceService(IInvoiceRepository repository) : IInvoiceService
    {
        private readonly IInvoiceRepository _repo = repository;

        public async Task<GeneralResponseDto<List<InvoiceListDto>>> GetAllAsync(Guid tenantId)
        {
            var data = await _repo.GetAllAsync(tenantId);
            return GeneralResponseDto<List<InvoiceListDto>>.Ok(200, "Invoices fetched", data);
        }

        public async Task<GeneralResponseDto<InvoiceDetailDto>> GetByIdAsync(Guid tenantId, Guid id)
        {
            var data = await _repo.GetByIdAsync(tenantId, id);
            if (data == null) return GeneralResponseDto<InvoiceDetailDto>.Failure(404, "Invoice not found");
            return GeneralResponseDto<InvoiceDetailDto>.Ok(200, "Invoice fetched", data);
        }

        public async Task<GeneralResponseDto<string>> CreateAsync(Guid tenantId, CreateInvoiceDto dto, Guid createdBy)
        {
            var id = await _repo.CreateAsync(tenantId, dto, createdBy);
            return GeneralResponseDto<string>.Ok(201, "Invoice created", id.ToString());
        }

        public async Task<GeneralResponseDto<string>> UpdateStatusAsync(Guid tenantId, Guid id, byte statusId, Guid modifiedBy)
        {
            await _repo.UpdateStatusAsync(tenantId, id, statusId, modifiedBy);
            return GeneralResponseDto<string>.Ok(200, "Invoice status updated");
        }

        public async Task<GeneralResponseDto<string>> DeleteAsync(Guid tenantId, Guid id, Guid deletedBy)
        {
            await _repo.SoftDeleteAsync(tenantId, id, deletedBy);
            return GeneralResponseDto<string>.Ok(200, "Invoice deleted");
        }
    }
}
