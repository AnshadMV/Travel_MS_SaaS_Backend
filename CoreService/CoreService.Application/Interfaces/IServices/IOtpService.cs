using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using CoreService.Application.DTOs.OtpDto;

namespace CoreService.Application.Interfaces.IServices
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