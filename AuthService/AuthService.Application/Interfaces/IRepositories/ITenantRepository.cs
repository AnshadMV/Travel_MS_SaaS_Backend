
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
    }

}
