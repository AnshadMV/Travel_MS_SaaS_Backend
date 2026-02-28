using CoreService.Application.DTOs.AuthDto;
using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.Interfaces.IServices
{
    public interface IAuthService
    {
        Task<GeneralResponseDto<AuthResponseDto>> LoginAsync(LoginRequestDto request);
        Task<GeneralResponseDto<AuthResponseDto>> RefreshAsync(RefreshRequestDto request);
        Task<GeneralResponseDto<string>> LogoutAsync(RefreshRequestDto request);
        Task<GeneralResponseDto<MeResponseDto>> GetMeAsync(Guid userId, Guid? tenantId);

    }

}
