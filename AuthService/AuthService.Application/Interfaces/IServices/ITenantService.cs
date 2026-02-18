using AuthService.Application.DTOs.GeneralDto.AuthService.Application.DTOs;
using AuthService.Application.DTOs.TenantDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.Interfaces.IServices
{
    public interface ITenantService
    {
        Task<GeneralResponseDto<string>> RegisterTenantAsync(RegisterTenantDto dto, Guid platformUserId);
        Task<GeneralResponseDto<string>> VerifyTenantAsync( Guid tenantId,VerifyTenantDto dto,Guid userId,string? tokenTenantId,List<string> roles);


    }

}
