using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenantService.Application.Interfaces.IRepositories
{
    using TenantService.Application.DTOs.InvoiceDto;
    public interface IInvoiceRepository
    {
        Task<List<InvoiceListDto>> GetAllAsync(Guid tenantId);
        Task<InvoiceDetailDto?> GetByIdAsync(Guid tenantId, Guid id);
        Task<Guid> CreateAsync(Guid tenantId, CreateInvoiceDto dto, Guid createdBy);
        Task UpdateStatusAsync(Guid tenantId, Guid id, byte statusId, Guid modifiedBy);
        Task SoftDeleteAsync(Guid tenantId, Guid id, Guid deletedBy);
    }
}

