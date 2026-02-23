using AuthService.Application.DTOs.GeneralDto.AuthService.Application.DTOs;
using AuthService.Application.DTOs.Permission;
using AuthService.Application.DTOs.PermissionDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.Interfaces.IServices
{
    public interface IPermissionService
    {
        Task<GeneralResponseDto<List<PermissionListDto>>> GetAllPermissionsAsync();
        Task<GeneralResponseDto<PermissionDetailDto>> GetPermissionByIdAsync(Guid id);
        Task<GeneralResponseDto<string>> CreatePermissionAsync(CreatePermissionDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> UpdatePermissionAsync(Guid id, UpdatePermissionDto dto, Guid modifiedBy);
        Task<GeneralResponseDto<string>> DeletePermissionAsync(Guid id, Guid deletedBy);
        Task<GeneralResponseDto<string>> TogglePermissionAsync(Guid id, Guid modifiedBy);
    }

}
