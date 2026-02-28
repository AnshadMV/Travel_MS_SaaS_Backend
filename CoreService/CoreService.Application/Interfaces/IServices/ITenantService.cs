using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using CoreService.Application.DTOs.TenantDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.Interfaces.IServices
{
    public interface ITenantService
    {
        Task<GeneralResponseDto<string>> RegisterTenantAsync(RegisterTenantDto dto, Guid platformUserId);
        Task<GeneralResponseDto<string>> VerifyTenantAsync( Guid tenantId,VerifyTenantDto dto,Guid userId,string? tokenTenantId,List<string> roles);
        Task<GeneralResponseDto<List<TenantListDto>>> GetAllTenantsAsync();
        Task<GeneralResponseDto<TenantDetailDto>> GetTenantByIdAsync(Guid tenantId);
        Task<GeneralResponseDto<string>> ToggleTenantActiveAsync(Guid tenantId, Guid performedBy);
        Task<GeneralResponseDto<string>> ChangeTenantStatusAsync(Guid tenantId, byte statusId, Guid performedBy);
        Task<GeneralResponseDto<string>> SoftDeleteTenantAsync(Guid tenantId, Guid performedBy);

        Task<GeneralResponseDto<string>> SubmitTenantVerificationDetailsAsync(
    Guid tenantId, VerifyTenantDto dto, Guid userId, List<string> roles);
    }

}
