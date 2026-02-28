using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenantService.Application.Interfaces.IRepositories
{
    using TenantService.Application.DTOs.VendorDto;
    public interface IVendorRepository
    {
        Task<List<VendorListDto>> GetAllAsync(Guid tenantId);
        Task<VendorListDto?> GetByIdAsync(Guid tenantId, Guid id);
        Task<Guid> CreateAsync(Guid tenantId, CreateVendorDto dto, Guid createdBy);
        Task UpdateAsync(Guid tenantId, Guid id, UpdateVendorDto dto, Guid modifiedBy);
        Task ToggleActiveAsync(Guid tenantId, Guid id, Guid modifiedBy);
        Task SoftDeleteAsync(Guid tenantId, Guid id, Guid deletedBy);

        // Inventory
        Task<List<InventoryItemDto>> GetInventoryAsync(Guid tenantId);
        Task<Guid> CreateInventoryItemAsync(Guid tenantId, CreateInventoryItemDto dto, Guid createdBy);
        Task SoftDeleteInventoryItemAsync(Guid tenantId, Guid itemId, Guid deletedBy);
    }
}
