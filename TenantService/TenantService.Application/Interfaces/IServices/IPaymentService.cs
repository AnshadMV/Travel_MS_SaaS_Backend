using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TenantService.Application.DTOs.Common;
using TenantService.Application.DTOs.PaymentDto;

namespace TenantService.Application.Interfaces.IServices
{
    public interface IPaymentService
    {
        Task<GeneralResponseDto<List<PaymentListDto>>> GetAllAsync(Guid tenantId);
        Task<GeneralResponseDto<string>> CreateAsync(Guid tenantId, CreatePaymentDto dto, Guid createdBy);
        Task<GeneralResponseDto<List<VendorPaymentDto>>> GetVendorPaymentsAsync(Guid tenantId);
        Task<GeneralResponseDto<string>> CreateVendorPaymentAsync(Guid tenantId, CreateVendorPaymentDto dto, Guid createdBy);
    }
}
