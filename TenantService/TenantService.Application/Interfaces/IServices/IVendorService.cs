using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TenantService.Application.DTOs.VendorDto;
using TenantService.Application.DTOs.Common;

namespace TenantService.Application.Interfaces.IServices
{
    public interface IVendorService
    {
        Task<GeneralResponseDto<List<VendorListDto>>> GetAllAsync(Guid tenantId);
        Task<GeneralResponseDto<VendorListDto>> GetByIdAsync(Guid tenantId, Guid id);
        Task<GeneralResponseDto<string>> CreateAsync(Guid tenantId, CreateVendorDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> UpdateAsync(Guid tenantId, Guid id, UpdateVendorDto dto, Guid modifiedBy);
        Task<GeneralResponseDto<string>> ToggleActiveAsync(Guid tenantId, Guid id, Guid modifiedBy);
        Task<GeneralResponseDto<string>> DeleteAsync(Guid tenantId, Guid id, Guid deletedBy);
        Task<GeneralResponseDto<List<InventoryItemDto>>> GetInventoryAsync(Guid tenantId);
        Task<GeneralResponseDto<string>> CreateInventoryItemAsync(Guid tenantId, CreateInventoryItemDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> DeleteInventoryItemAsync(Guid tenantId, Guid itemId, Guid deletedBy);
    }
}
