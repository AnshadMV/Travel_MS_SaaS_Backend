using AuthService.Application.DTOs.StaffDto;

namespace AuthService.Application.Interfaces.IRepositories
{
    public interface IStaffRepository
    {
        Task<Guid> CreateStaffAsync(Guid tenantId, string roleName, CreateGuideDto dto, Guid createdBy);
        Task<Guid> CreateTravelerAsync(Guid tenantId, CreateTravelerDto dto, Guid createdBy);
        Task<List<StaffListDto>> GetStaffByRoleAsync(Guid tenantId, string roleName);
        Task<StaffDetailDto?> GetStaffByIdAsync(Guid tenantId, Guid userId);
        Task UpdateStaffAsync(Guid tenantId, Guid userId, UpdateStaffDto dto, Guid modifiedBy);
        Task SoftDeleteStaffAsync(Guid tenantId, Guid userId, Guid deletedBy);
        Task ToggleStaffActiveAsync(Guid tenantId, Guid userId, Guid modifiedBy);
    }
}