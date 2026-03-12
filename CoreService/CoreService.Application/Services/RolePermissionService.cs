using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using CoreService.Application.DTOs.RolePermissionDto;
using CoreService.Application.Interfaces.IRepositories;
using CoreService.Application.Interfaces.IServices;

namespace CoreService.Application.Services
{
    public class RolePermissionService(IRolePermissionRepository repository) : IRolePermissionService
    {
        private readonly IRolePermissionRepository _repository = repository;

        public async Task<GeneralResponseDto<List<TenantRoleDto>>> GetTenantRolesAsync(Guid tenantId)
        {
            var data = await _repository.GetTenantRolesAsync(tenantId);
            return GeneralResponseDto<List<TenantRoleDto>>.Success(
                200, "Roles fetched successfully", data);
        }

        public async Task<GeneralResponseDto<RolePermissionsDto>> GetRolePermissionsAsync(
            Guid tenantId, Guid roleId)
        {
            var data = await _repository.GetRolePermissionsAsync(tenantId, roleId);

            if (data == null)
                throw new ArgumentException("Role not found for this tenant");

            return GeneralResponseDto<RolePermissionsDto>.Success(
                200, "Role permissions fetched successfully", data);
        }

        public async Task<GeneralResponseDto<string>> AssignPermissionsAsync(
            Guid tenantId, Guid roleId, AssignPermissionsDto dto, Guid assignedBy)
        {
            if (dto.PermissionIds == null || dto.PermissionIds.Count == 0)
                throw new ArgumentException("At least one permission must be provided");

            // Verify role belongs to this tenant
            var role = await _repository.GetRolePermissionsAsync(tenantId, roleId);
            if (role == null)
                throw new ArgumentException("Role not found for this tenant");

            await _repository.AssignPermissionsAsync(roleId, dto.PermissionIds, assignedBy);

            return GeneralResponseDto<string>.Success(
                200, $"{dto.PermissionIds.Count} permission(s) assigned successfully");
        }

        public async Task<GeneralResponseDto<string>> RevokePermissionsAsync(
            Guid tenantId, Guid roleId, RevokePermissionsDto dto, Guid revokedBy)
        {
            if (dto.PermissionIds == null || dto.PermissionIds.Count == 0)
                throw new ArgumentException("At least one permission must be provided");

            // Verify role belongs to this tenant
            var role = await _repository.GetRolePermissionsAsync(tenantId, roleId);
            if (role == null)
                throw new ArgumentException("Role not found for this tenant");

            await _repository.RevokePermissionsAsync(roleId, dto.PermissionIds, revokedBy);

            return GeneralResponseDto<string>.Success(
                200, $"{dto.PermissionIds.Count} permission(s) revoked successfully");
        }


        // Add to RolePermissionService.cs

        public async Task<GeneralResponseDto<GlobalAssignResultDto>> GlobalAssignPermissionAsync(
     GlobalAssignDto dto, Guid assignedBy)
        {
            if (dto.PermissionCodes == null || dto.PermissionCodes.Count == 0)
                throw new ArgumentException("At least one permission code is required");

            var result = await _repository.GlobalAssignPermissionAsync(dto, assignedBy);

            var message = result.NotFoundCodes.Count > 0
                ? $"Assigned {result.ProcessedCodes.Count} permission(s). Not found: {string.Join(", ", result.NotFoundCodes)}"
                : $"All {result.ProcessedCodes.Count} permission(s) assigned to '{dto.RoleName}' across {result.TenantsAssigned} tenant(s)";

            return GeneralResponseDto<GlobalAssignResultDto>.Success(200, message, result);
        }

        public async Task<GeneralResponseDto<GlobalRevokeResultDto>> GlobalRevokePermissionAsync(
            GlobalRevokeDto dto, Guid revokedBy)
        {
            if (dto.PermissionCodes == null || dto.PermissionCodes.Count == 0)
                throw new ArgumentException("At least one permission code is required");

            var result = await _repository.GlobalRevokePermissionAsync(dto, revokedBy);

            var message = result.NotFoundCodes.Count > 0
                ? $"Revoked {result.ProcessedCodes.Count} permission(s). Not found: {string.Join(", ", result.NotFoundCodes)}"
                : $"All {result.ProcessedCodes.Count} permission(s) revoked from '{dto.RoleName}' across {result.TenantsAffected} tenant(s)";

            return GeneralResponseDto<GlobalRevokeResultDto>.Success(200, message, result);
        }

    }
}