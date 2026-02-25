
using AuthService.Application.DTOs.TenantDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.Interfaces.IRepositories
{
    public interface ITenantRepository
    {
        Task RegisterTenantAsync(RegisterTenantDto dto, Guid platformUserId);
        Task VerifyTenantAsync(Guid tenantId,VerifyTenantDto dto,Guid verifiedByUserId);
        Task<List<TenantListDto>> GetAllTenantsAsync();
        Task<TenantDetailDto?> GetTenantByIdAsync(Guid tenantId);
        Task ToggleTenantActiveAsync(Guid tenantId, Guid performedBy);
        Task ChangeTenantStatusAsync(Guid tenantId, byte statusId, Guid performedBy);

        Task SoftDeleteTenantAsync(Guid tenantId, Guid performedBy);
        Task<TenantStatusDto?> GetTenantStatusAsync(Guid tenantId);

    }

}
