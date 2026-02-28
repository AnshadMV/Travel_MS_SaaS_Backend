using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenantService.Application.Interfaces.IRepositories
{
    using TenantService.Application.DTOs.PaymentDto;
    public interface IPaymentRepository
    {
        Task<List<PaymentListDto>> GetAllAsync(Guid tenantId);
        Task<Guid> CreateAsync(Guid tenantId, CreatePaymentDto dto, Guid createdBy);

        Task<List<VendorPaymentDto>> GetVendorPaymentsAsync(Guid tenantId);
        Task<Guid> CreateVendorPaymentAsync(Guid tenantId, CreateVendorPaymentDto dto, Guid createdBy);
    }
}

