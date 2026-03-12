using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using CoreService.Application.DTOs.PlatformUserDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.Interfaces.IServices
{
    public interface IPlatformUserService
    {
        Task<GeneralResponseDto<List<PlatformUserListDto>>> GetAllPlatformUsersAsync();
        Task<GeneralResponseDto<PlatformUserDetailDto>> GetPlatformUserByIdAsync(Guid userId);
        Task<GeneralResponseDto<string>> CreatePlatformUserAsync(CreatePlatformUserDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> UpdatePlatformUserAsync(Guid userId, UpdatePlatformUserDto dto, Guid modifiedBy);
        Task<GeneralResponseDto<string>> TogglePlatformUserActiveAsync(Guid userId, Guid modifiedBy);
        Task<GeneralResponseDto<string>> DeletePlatformUserAsync(Guid userId, Guid deletedBy);
    }

}
