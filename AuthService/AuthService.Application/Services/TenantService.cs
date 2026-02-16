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
    public class TenantService : ITenantService
    {
        private readonly ITenantRepository _repository;

        public TenantService(ITenantRepository repository)
        {
            _repository = repository;
        }

        public async Task<GeneralResponseDto<string>> RegisterTenantAsync(RegisterTenantDto dto, Guid platformUserId)
        {
            await _repository.RegisterTenantAsync(dto, platformUserId);

            return GeneralResponseDto<string>.Success("Tenant created successfully");
        }
    }


}
