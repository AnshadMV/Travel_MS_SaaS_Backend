using CoreService.Application.DTOs.AuthDto;
using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;

namespace CoreService.Application.Interfaces.IServices
{
    public interface IOAuthService
    {
        // Returns the Google OAuth redirect URL
        string GetGoogleAuthUrl();

        // Handles the callback, exchanges code, returns your JWT
        Task<GeneralResponseDto<AuthResponseDto>> GoogleCallbackAsync(string code);
    }
}