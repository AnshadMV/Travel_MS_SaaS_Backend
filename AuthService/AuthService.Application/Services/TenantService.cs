using AuthService.Application.DTOs.GeneralDto.AuthService.Application.DTOs;
using AuthService.Application.DTOs.TenantDto;
using AuthService.Application.Interfaces.IRepositories;
using AuthService.Application.Interfaces.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.Services
{
    public class TenantService(ITenantRepository repository) : ITenantService
    {
        private readonly ITenantRepository _repository = repository;

        public async Task<GeneralResponseDto<string>> RegisterTenantAsync(RegisterTenantDto dto, Guid platformUserId)
        {
            await _repository.RegisterTenantAsync(dto, platformUserId);

            return GeneralResponseDto<string>.Success(201,"Tenant created successfully");
        }
        public async Task<GeneralResponseDto<string>> VerifyTenantAsync(
    Guid tenantId,
    VerifyTenantDto dto,
    Guid userId,
    string? tokenTenantId,
    List<string> roles)
        {
            if (!roles.Contains("PlatformSuperAdmin") &&
                !roles.Contains("TenantAdmin"))
            {
                return GeneralResponseDto<string>.Failure(
                    403,
                    "Not authorized to verify tenant"
                );
            }

            if (roles.Contains("TenantAdmin") &&
                !roles.Contains("PlatformSuperAdmin"))
            {
                if (string.IsNullOrEmpty(tokenTenantId) ||
                    tenantId != Guid.Parse(tokenTenantId))
                {
                    return GeneralResponseDto<string>.Failure(
                        403,
                        "You can verify only your own tenant"
                    );
                }
            }

            await _repository.VerifyTenantAsync(tenantId, dto, userId);

            return GeneralResponseDto<string>.Success(
                200,
                "Tenant verified successfully");
        }


    }


}
