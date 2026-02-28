// ================================================================
// File: CoreService.Application/Services/DefaultRolePermissionService.cs
// ================================================================
using CoreService.Application.DTOs.DefaultRolePermissionDto;
using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using CoreService.Application.Interfaces.IRepositories;
using CoreService.Application.Interfaces.IServices;

namespace CoreService.Application.Services
{
    public class DefaultRolePermissionService(IDefaultRolePermissionRepository repository)
        : IDefaultRolePermissionService
    {
        private readonly IDefaultRolePermissionRepository _repository = repository;

        public async Task<GeneralResponseDto<List<DefaultRolePermissionListDto>>> GetAllDefaultsAsync()
        {
            var data = await _repository.GetAllDefaultsAsync();
            return GeneralResponseDto<List<DefaultRolePermissionListDto>>.Success(
                200, "Default permissions fetched successfully", data);
        }

        public async Task<GeneralResponseDto<string>> AddDefaultPermissionsAsync(
            AddDefaultPermissionDto dto, Guid createdBy)
        {
            var validRoles = new[] { "TenantAdmin", "Guide", "Traveler" };
            if (!validRoles.Contains(dto.RoleName))
                throw new ArgumentException($"RoleName must be one of: {string.Join(", ", validRoles)}");

            if (dto.PermissionIds == null || dto.PermissionIds.Count == 0)
                throw new ArgumentException("At least one PermissionId is required");

            await _repository.AddDefaultPermissionsAsync(dto, createdBy);

            return GeneralResponseDto<string>.Success(
                200,
                $"{dto.PermissionIds.Count} permission(s) added to '{dto.RoleName}' defaults. " +
                $"New tenants registered from now will receive these permissions automatically.");
        }

        public async Task<GeneralResponseDto<string>> RemoveDefaultPermissionsAsync(
            RemoveDefaultPermissionDto dto, Guid deletedBy)
        {
            if (dto.PermissionIds == null || dto.PermissionIds.Count == 0)
                throw new ArgumentException("At least one PermissionId is required");

            await _repository.RemoveDefaultPermissionsAsync(dto, deletedBy);

            return GeneralResponseDto<string>.Success(
                200,
                $"{dto.PermissionIds.Count} permission(s) removed from '{dto.RoleName}' defaults. " +
                $"Existing tenants are NOT affected. Only new tenant registrations going forward.");
        }
    }
}