using AuthService.Application.DTOs.AuthDto;
using AuthService.Application.Interfaces.IServices;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace AuthService.Infrastructure.Service
{
    public class GoogleAuthProvider(
        IOptions<OAuthSettings> options,
        HttpClient httpClient) : IGoogleAuthProvider
    {
        private readonly GoogleOAuthSettings _settings = options.Value.Google;
        private readonly HttpClient _http = httpClient;

        // ── STEP 1: Exchange authorization code for access token ──
        public async Task<string> ExchangeCodeForAccessTokenAsync(string code)
        {
            var tokenRequest = new Dictionary<string, string>
            {
                ["code"] = code,
                ["client_id"] = _settings.ClientId,
                ["client_secret"] = _settings.ClientSecret,
                ["redirect_uri"] = _settings.RedirectUri,
                ["grant_type"] = "authorization_code"
            };

            var response = await _http.PostAsync(
                "https://oauth2.googleapis.com/token",
                new FormUrlEncodedContent(tokenRequest));

            if (!response.IsSuccessStatusCode)
                throw new UnauthorizedAccessException("Failed to exchange Google auth code");

            var json = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(json);
            var token = doc.RootElement.GetProperty("access_token").GetString();

            if (string.IsNullOrEmpty(token))
                throw new UnauthorizedAccessException("Google access token is empty");

            return token;
        }

        // ── STEP 2: Use access token to get user info ─────────────
        public async Task<GoogleUserInfoDto> GetUserInfoAsync(string accessToken)
        {
            var request = new HttpRequestMessage(
                HttpMethod.Get,
                "https://www.googleapis.com/oauth2/v3/userinfo");

            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _http.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                throw new UnauthorizedAccessException("Failed to get Google user info");

            var json = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(json);

            return new GoogleUserInfoDto
            {
                Email = doc.RootElement.GetProperty("email").GetString()!,
                Name = doc.RootElement.TryGetProperty("name", out var n)
                            ? n.GetString()! : "",
                Sub = doc.RootElement.GetProperty("sub").GetString()!
            };
        }
    }
}