using CoreService.Application.DTOs.AuthDto;
using CoreService.Application.DTOs.TenantDto;
using CoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.Interfaces.IRepositories
{
    public interface IUserRepository
    {
        Task<LoginCheckDto?> GetLoginCheckAsync(string email);
        Task<Users?> GetByEmailAsync( string email);
        Task CreateAsync(Users user);
        Task<List<string>> GetUserRolesAsync(Guid userId, Guid? tenantId);
        Task<Users?> GetByIdAsync(Guid id);
        Task<MeResponseDto?> GetProfileAsync(Guid userId, Guid? tenantId);
        Task<List<string>> GetUserPermissionsAsync(Guid userId, Guid? tenantId);
        Task UpdateLastLoginAsync(Guid userId);

    }

}
