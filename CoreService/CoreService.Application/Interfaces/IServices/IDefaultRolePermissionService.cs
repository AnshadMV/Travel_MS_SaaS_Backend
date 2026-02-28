using CoreService.Application.DTOs.DefaultRolePermissionDto;
using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.Interfaces.IServices
{
    public interface IDefaultRolePermissionService
    {
        Task<GeneralResponseDto<List<DefaultRolePermissionListDto>>> GetAllDefaultsAsync();
        Task<GeneralResponseDto<string>> AddDefaultPermissionsAsync(AddDefaultPermissionDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> RemoveDefaultPermissionsAsync(RemoveDefaultPermissionDto dto, Guid deletedBy);
    }

}
