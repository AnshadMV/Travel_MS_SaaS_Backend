using AuthService.Application.DTOs.AuthDto;

namespace AuthService.Application.Interfaces.IServices
{
    // Abstracts the Google HTTP calls — keeps OAuthService testable
    public interface IGoogleAuthProvider
    {
        Task<string> ExchangeCodeForAccessTokenAsync(string code);
        Task<GoogleUserInfoDto> GetUserInfoAsync(string accessToken);
    }
}