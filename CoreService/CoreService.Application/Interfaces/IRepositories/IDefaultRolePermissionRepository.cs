using CoreService.Application.DTOs.DefaultRolePermissionDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.Interfaces.IRepositories
{
    public interface IDefaultRolePermissionRepository
    {
        Task<List<DefaultRolePermissionListDto>> GetAllDefaultsAsync();
        Task AddDefaultPermissionsAsync(AddDefaultPermissionDto dto, Guid createdBy);
        Task RemoveDefaultPermissionsAsync(RemoveDefaultPermissionDto dto, Guid deletedBy);
    }

}
