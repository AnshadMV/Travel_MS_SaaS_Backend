using AuthService.Application.DTOs.GeneralDto.AuthService.Application.DTOs;
using AuthService.Application.DTOs.StaffDto;

namespace AuthService.Application.Interfaces.IServices
{
    public interface IStaffService
    {
        Task<GeneralResponseDto<string>> CreateGuideAsync(Guid tenantId, CreateGuideDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> CreateTravelerAsync(Guid tenantId, CreateTravelerDto dto, Guid createdBy);
        Task<GeneralResponseDto<List<StaffListDto>>> GetGuidesAsync(Guid tenantId);
        Task<GeneralResponseDto<List<StaffListDto>>> GetTravelersAsync(Guid tenantId);
        Task<GeneralResponseDto<StaffDetailDto>> GetStaffByIdAsync(Guid tenantId, Guid userId);
        Task<GeneralResponseDto<string>> UpdateStaffAsync(Guid tenantId, Guid userId, UpdateStaffDto dto, Guid modifiedBy);
        Task<GeneralResponseDto<string>> DeleteStaffAsync(Guid tenantId, Guid userId, Guid deletedBy);
        Task<GeneralResponseDto<string>> ToggleStaffActiveAsync(Guid tenantId, Guid userId, Guid modifiedBy);
    }
}