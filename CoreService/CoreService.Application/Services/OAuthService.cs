using CoreService.Application.DTOs.AuthDto;
using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using CoreService.Application.Interfaces.IRepositories;
using CoreService.Application.Interfaces.IServices;
using CoreService.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CoreService.Application.Services
{
    public class OAuthService(
        IGoogleAuthProvider googleAuthProvider,
        IUserRepository userRepo,
        IRefreshTokenRepository refreshRepo,
        IConfiguration config) : IOAuthService
    {
        private readonly IGoogleAuthProvider _googleProvider = googleAuthProvider;
        private readonly IUserRepository _userRepo = userRepo;
        private readonly IRefreshTokenRepository _refreshRepo = refreshRepo;
        private readonly IConfiguration _config = config;

        // ── GET GOOGLE REDIRECT URL ───────────────────────────────
        public string GetGoogleAuthUrl()
        {
            var clientId = _config["OAuth:Google:ClientId"];
            var redirectUri = _config["OAuth:Google:RedirectUri"];

            var url = "https://accounts.google.com/o/oauth2/v2/auth" +
                      $"?client_id={clientId}" +
                      $"&redirect_uri={Uri.EscapeDataString(redirectUri!)}" +
                      "&response_type=code" +
                      "&scope=email%20profile" +
                      "&access_type=offline";

            return url;
        }

        // ── HANDLE GOOGLE CALLBACK ────────────────────────────────
        public async Task<GeneralResponseDto<AuthResponseDto>> GoogleCallbackAsync(string code)
        {
            // 1. Exchange code → access token
            var accessToken = await _googleProvider.ExchangeCodeForAccessTokenAsync(code);

            // 2. Get user info from Google
            var googleUser = await _googleProvider.GetUserInfoAsync(accessToken);

            // 3. Find user in YOUR database by email
            var check = await _userRepo.GetLoginCheckAsync(googleUser.Email);

            if (check == null)
                throw new UnauthorizedAccessException(
                    "No account found for this Google email. " +
                    "Please contact your administrator.");

            // 4. Standard account checks — same as normal login
            if (check.IsBlocked)
                throw new UnauthorizedAccessException("Your account is blocked");

            if (!check.UserIsActive)
                throw new UnauthorizedAccessException("Your account is inactive");

            if (check.TenantId.HasValue)
            {
                if (check.TenantIsDeleted == true || check.TenantIsActive == false)
                    throw new UnauthorizedAccessException("Tenant is inactive or suspended");

                if (check.SubscriptionEndDate == null ||
                    check.SubscriptionEndDate < DateTime.UtcNow)
                    throw new UnauthorizedAccessException("Tenant subscription is expired");
            }

            // 5. Update LastLoginAt
            await _userRepo.UpdateLastLoginAsync(check.UserId);

            // 6. Build Users entity for token generation
            var user = new Users
            {
                Id = check.UserId,
                TenantId = check.TenantId,
                Email = check.Email,
                PasswordHash = check.PasswordHash,
                IsActive = check.UserIsActive,
                IsBlocked = check.IsBlocked
            };

            // 7. Generate YOUR JWT — reuses exact same logic
            var tokens = await GenerateTokensAsync(user);

            return GeneralResponseDto<AuthResponseDto>.Success(
                200, "Google login successful", tokens);
        }

        // ── GENERATE JWT — same logic as AutheService ─────────────
        private async Task<AuthResponseDto> GenerateTokensAsync(Users user)
        {
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]!);
            var roles = await _userRepo.GetUserRolesAsync(user.Id, user.TenantId);

            var claims = new List<Claim>
            {
                new("userId",   user.Id.ToString()),
                new("tenantId", user.TenantId?.ToString() ?? ""),
                new(ClaimTypes.Email, user.Email)
            };

            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(15),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var handler = new JwtSecurityTokenHandler();
            var token = handler.CreateToken(tokenDescriptor);

            var refresh = new RefreshTokens
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = Guid.NewGuid().ToString(),
                ExpiresOn = DateTime.UtcNow.AddDays(7)
            };

            await _refreshRepo.CreateAsync(refresh);

            return new AuthResponseDto
            {
                AccessToken = handler.WriteToken(token),
                RefreshToken = refresh.Token
            };
        }
    }
}