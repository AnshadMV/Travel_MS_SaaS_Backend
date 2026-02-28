using CoreService.Application.DTOs.PlatformUserDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.Interfaces.IRepositories
{
    public interface IPlatformUserRepository
    {
        Task<List<PlatformUserListDto>> GetAllPlatformUsersAsync();
        Task<PlatformUserDetailDto?> GetPlatformUserByIdAsync(Guid userId);
        Task<Guid> CreatePlatformUserAsync(CreatePlatformUserDto dto, Guid createdBy);
        Task UpdatePlatformUserAsync(Guid userId, UpdatePlatformUserDto dto, Guid modifiedBy);
        Task TogglePlatformUserActiveAsync(Guid userId, Guid modifiedBy);
        Task SoftDeletePlatformUserAsync(Guid userId, Guid deletedBy);
    }

}
