using AuthService.Application.DTOs.GeneralDto.AuthService.Application.DTOs;
using AuthService.Application.DTOs.StaffDto;
using AuthService.Application.Interfaces.IRepositories;
using AuthService.Application.Interfaces.IServices;

namespace AuthService.Application.Services
{
    public class StaffService(IStaffRepository repository) : IStaffService
    {
        private readonly IStaffRepository _repository = repository;

        public async Task<GeneralResponseDto<string>> CreateGuideAsync(
            Guid tenantId, CreateGuideDto dto, Guid createdBy)
        {
            var newId = await _repository.CreateStaffAsync(tenantId, "Guide", dto, createdBy);
            return GeneralResponseDto<string>.Success(201, "Guide created successfully", newId.ToString());
        }

        public async Task<GeneralResponseDto<string>> CreateTravelerAsync(
            Guid tenantId, CreateTravelerDto dto, Guid createdBy)
        {
            var newId = await _repository.CreateTravelerAsync(tenantId, dto, createdBy);
            return GeneralResponseDto<string>.Success(201, "Traveler created successfully", newId.ToString());
        }

        public async Task<GeneralResponseDto<List<StaffListDto>>> GetGuidesAsync(Guid tenantId)
        {
            var data = await _repository.GetStaffByRoleAsync(tenantId, "Guide");
            return GeneralResponseDto<List<StaffListDto>>.Success(200, "Guides fetched successfully", data);
        }

        public async Task<GeneralResponseDto<List<StaffListDto>>> GetTravelersAsync(Guid tenantId)
        {
            var data = await _repository.GetStaffByRoleAsync(tenantId, "Traveler");
            return GeneralResponseDto<List<StaffListDto>>.Success(200, "Travelers fetched successfully", data);
        }

        public async Task<GeneralResponseDto<StaffDetailDto>> GetStaffByIdAsync(Guid tenantId, Guid userId)
        {
            var data = await _repository.GetStaffByIdAsync(tenantId, userId);
            if (data == null)
                return GeneralResponseDto<StaffDetailDto>.Failure(404, "Staff member not found");
            return GeneralResponseDto<StaffDetailDto>.Success(200, "Staff detail fetched", data);
        }

        public async Task<GeneralResponseDto<string>> UpdateStaffAsync(
            Guid tenantId, Guid userId, UpdateStaffDto dto, Guid modifiedBy)
        {
            await _repository.UpdateStaffAsync(tenantId, userId, dto, modifiedBy);
            return GeneralResponseDto<string>.Success(200, "Staff member updated successfully");
        }

        public async Task<GeneralResponseDto<string>> DeleteStaffAsync(
            Guid tenantId, Guid userId, Guid deletedBy)
        {
            await _repository.SoftDeleteStaffAsync(tenantId, userId, deletedBy);
            return GeneralResponseDto<string>.Success(200, "Staff member deleted successfully");
        }

        public async Task<GeneralResponseDto<string>> ToggleStaffActiveAsync(
            Guid tenantId, Guid userId, Guid modifiedBy)
        {
            await _repository.ToggleStaffActiveAsync(tenantId, userId, modifiedBy);
            return GeneralResponseDto<string>.Success(200, "Staff active status toggled");
        }
    }
}