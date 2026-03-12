using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TenantService.Application.DTOs.InvoiceDto;
using TenantService.Application.DTOs.Common;

namespace TenantService.Application.Interfaces.IServices
{
    public interface IInvoiceService
    {
        Task<GeneralResponseDto<List<InvoiceListDto>>> GetAllAsync(Guid tenantId);
        Task<GeneralResponseDto<InvoiceDetailDto>> GetByIdAsync(Guid tenantId, Guid id);
        Task<GeneralResponseDto<string>> CreateAsync(Guid tenantId, CreateInvoiceDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> UpdateStatusAsync(Guid tenantId, Guid id, byte statusId, Guid modifiedBy);
        Task<GeneralResponseDto<string>> DeleteAsync(Guid tenantId, Guid id, Guid deletedBy);
    }
}
