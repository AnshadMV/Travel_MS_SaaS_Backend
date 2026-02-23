using AuthService.Application.DTOs.Permission;
using AuthService.Application.DTOs.PermissionDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.Interfaces.IRepositories
{
    public interface IPermissionRepository
    {
        Task<List<PermissionListDto>> GetAllPermissionsAsync();
        Task<PermissionDetailDto?> GetPermissionByIdAsync(Guid id);
        Task<Guid> CreatePermissionAsync(CreatePermissionDto dto, Guid createdBy);
        Task UpdatePermissionAsync(Guid id, UpdatePermissionDto dto, Guid modifiedBy);
        Task SoftDeletePermissionAsync(Guid id, Guid deletedBy);
        Task TogglePermissionActiveAsync(Guid id, Guid modifiedBy);
    }

}
