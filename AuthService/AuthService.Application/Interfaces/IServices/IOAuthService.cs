using AuthService.Application.DTOs.AuthDto;
using AuthService.Application.DTOs.GeneralDto.AuthService.Application.DTOs;

namespace AuthService.Application.Interfaces.IServices
{
    public interface IOAuthService
    {
        // Returns the Google OAuth redirect URL
        string GetGoogleAuthUrl();

        // Handles the callback, exchanges code, returns your JWT
        Task<GeneralResponseDto<AuthResponseDto>> GoogleCallbackAsync(string code);
    }
}