// ================================================================
// File: CoreService.Application/Services/PermissionService.cs
// ================================================================
using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using CoreService.Application.DTOs.Permission;
using CoreService.Application.DTOs.PermissionDto;
using CoreService.Application.Interfaces.IRepositories;
using CoreService.Application.Interfaces.IServices;

namespace CoreService.Application.Services
{
    public class PermissionService(IPermissionRepository repository) : IPermissionService
    {
        private readonly IPermissionRepository _repository = repository;

        public async Task<GeneralResponseDto<List<PermissionListDto>>> GetAllPermissionsAsync()
        {
            var data = await _repository.GetAllPermissionsAsync();
            return GeneralResponseDto<List<PermissionListDto>>.Success(200, "Permissions fetched successfully", data);
        }

        public async Task<GeneralResponseDto<PermissionDetailDto>> GetPermissionByIdAsync(Guid id)
        {
            var data = await _repository.GetPermissionByIdAsync(id);
            if (data == null)
                throw new ArgumentException("Permission not found");

            return GeneralResponseDto<PermissionDetailDto>.Success(200, "Permission fetched successfully", data);
        }

        public async Task<GeneralResponseDto<string>> CreatePermissionAsync(CreatePermissionDto dto, Guid createdBy)
        {
            // Force code to uppercase — e.g. staff_guide_create → STAFF_GUIDE_CREATE
            dto.Code = dto.Code.Trim().ToUpper();

            var newId = await _repository.CreatePermissionAsync(dto, createdBy);
            return GeneralResponseDto<string>.Success(201, "Permission created successfully", newId.ToString());
        }

        public async Task<GeneralResponseDto<string>> UpdatePermissionAsync(Guid id, UpdatePermissionDto dto, Guid modifiedBy)
        {
            await _repository.UpdatePermissionAsync(id, dto, modifiedBy);
            return GeneralResponseDto<string>.Success(200, "Permission updated successfully");
        }

        public async Task<GeneralResponseDto<string>> DeletePermissionAsync(Guid id, Guid deletedBy)
        {
            await _repository.SoftDeletePermissionAsync(id, deletedBy);
            return GeneralResponseDto<string>.Success(200, "Permission deleted successfully");
        }

        public async Task<GeneralResponseDto<string>> TogglePermissionAsync(Guid id, Guid modifiedBy)
        {
            await _repository.TogglePermissionActiveAsync(id, modifiedBy);
            return GeneralResponseDto<string>.Success(200, "Permission status toggled successfully");
        }
    }
}