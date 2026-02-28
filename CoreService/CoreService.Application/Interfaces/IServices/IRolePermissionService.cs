using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using CoreService.Application.DTOs.RolePermissionDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.Interfaces.IServices
{
    public interface IRolePermissionService
    {
        Task<GeneralResponseDto<List<TenantRoleDto>>> GetTenantRolesAsync(Guid tenantId);
        Task<GeneralResponseDto<RolePermissionsDto>> GetRolePermissionsAsync(Guid tenantId, Guid roleId);
        Task<GeneralResponseDto<string>> AssignPermissionsAsync(Guid tenantId, Guid roleId, AssignPermissionsDto dto, Guid assignedBy);
        Task<GeneralResponseDto<string>> RevokePermissionsAsync(Guid tenantId, Guid roleId, RevokePermissionsDto dto, Guid revokedBy);
        Task<GeneralResponseDto<GlobalAssignResultDto>> GlobalAssignPermissionAsync(GlobalAssignDto dto, Guid assignedBy);
        Task<GeneralResponseDto<GlobalRevokeResultDto>> GlobalRevokePermissionAsync(GlobalRevokeDto dto, Guid revokedBy);
    }

}
