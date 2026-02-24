using AuthService.Application.DTOs.GeneralDto.AuthService.Application.DTOs;
using AuthService.Application.DTOs.OtpDto;

namespace AuthService.Application.Interfaces.IServices
{
    public interface IOtpService
    {
        Task<GeneralResponseDto<SendOtpResponseDto>> SendVerificationOtpAsync(
            Guid userId, Guid tenantId);

        Task<GeneralResponseDto<string>> VerifyEmailOtpAsync(
            Guid userId, Guid tenantId, VerifyOtpDto dto);

        Task<GeneralResponseDto<SendOtpResponseDto>> PlatformSendVerificationOtpAsync(
            Guid tenantId);
    }
}