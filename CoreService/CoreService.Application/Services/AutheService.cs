using CoreService.Application.DTOs.AuditDto;
using CoreService.Application.DTOs.AuthDto;
using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using CoreService.Application.Interfaces.IRepositories;
using CoreService.Application.Interfaces.IServices;
using CoreService.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
namespace CoreService.Application.Services
{
    public class AutheService(
        IUserRepository userRepo,
        IRefreshTokenRepository refreshRepo,
        IConfiguration config,
         IAuditService auditService,          
    IHttpContextAccessor httpContext)
        : IAuthService
    {
        private readonly IUserRepository _userRepo = userRepo;
        private readonly IRefreshTokenRepository _refreshRepo = refreshRepo;
        private readonly IConfiguration _config = config;
        private readonly IAuditService _auditService = auditService;        // ✅
        private readonly IHttpContextAccessor _httpContext = httpContext;    // ✅

        public async Task<GeneralResponseDto<AuthResponseDto>> LoginAsync(LoginRequestDto request)
        {
            // Extract IP + Device for audit
            var ip = _httpContext.HttpContext?.Connection.RemoteIpAddress?.ToString();
            var deviceInfo = _httpContext.HttpContext?.Request.Headers["User-Agent"].ToString();

            var check = await _userRepo.GetLoginCheckAsync(request.Email);

            // ── Failed login — user not found or blocked ─────────────
            if (check == null || check.IsBlocked)
            {
                // Log failed attempt if user exists at all
                if (check != null)
                {
                    await _auditService.LogLoginAsync(new WriteLoginAuditDto
                    {
                        UserId = check.UserId,
                        TenantId = check.TenantId,
                        IpAddress = ip,
                        DeviceInfo = deviceInfo,
                        Status = "Failed"
                    });
                }
                throw new UnauthorizedAccessException("Invalid credentials");
            }


            // ── Failed login — wrong password ─────────────────────────
            if (!BCrypt.Net.BCrypt.Verify(request.Password, check.PasswordHash))
            {
                await _auditService.LogLoginAsync(new WriteLoginAuditDto
                {
                    UserId = check.UserId,
                    TenantId = check.TenantId,
                    IpAddress = ip,
                    DeviceInfo = deviceInfo,
                    Status = "Failed"
                });
                throw new UnauthorizedAccessException("Invalid credentials");
            }

            if (!check.UserIsActive)
                throw new UnauthorizedAccessException("Your account is inactive");

            // ── Tenant checks (only for tenant users) ────────────────────
            if (check.TenantId.HasValue)
            {
                if (check.TenantIsDeleted == true || check.TenantIsActive == false)
                    throw new UnauthorizedAccessException("Tenant is inactive or suspended");

                if (check.SubscriptionEndDate == null || check.SubscriptionEndDate < DateTime.UtcNow)
                    throw new UnauthorizedAccessException("Tenant subscription is expired or inactive");
            }

            // ── All checks passed — update LastLoginAt + issue tokens ────
            await _userRepo.UpdateLastLoginAsync(check.UserId);
            await _auditService.LogLoginAsync(new WriteLoginAuditDto
            {
                UserId = check.UserId,
                TenantId = check.TenantId,
                IpAddress = ip,
                DeviceInfo = deviceInfo,
                Status = "Success"                          // ✅
            });
            // Map to Users entity for GenerateTokens (which needs Id + TenantId)
            var user = new Users
            {
                Id = check.UserId,
                TenantId = check.TenantId,
                Email = check.Email,
                PasswordHash = check.PasswordHash,
                IsActive = check.UserIsActive,
                IsBlocked = check.IsBlocked
            };

            var tokens = await GenerateTokens(user);

            return GeneralResponseDto<AuthResponseDto>.Success(200, "Login successful", tokens);
        }
        private async Task<AuthResponseDto> GenerateTokens(Users user)
        {
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);

            var roles = await _userRepo.GetUserRolesAsync(user.Id, user.TenantId);

            var claims = new List<Claim>
    {
        new("userId", user.Id.ToString()),
        new("tenantId", user.TenantId?.ToString() ?? ""),
        new(ClaimTypes.Email, user.Email)
    };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(90),
                Issuer = _config["Jwt:Issuer"],              
                Audience = _config["Jwt:Audience"],
                SigningCredentials =
                    new SigningCredentials(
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
                ExpiresOn = DateTime.UtcNow.AddDays(14)
            };

            await _refreshRepo.CreateAsync(refresh);

            return new AuthResponseDto
            {
                AccessToken = handler.WriteToken(token),
                RefreshToken = refresh.Token
            };
        }
        public async Task<GeneralResponseDto<AuthResponseDto>> RefreshAsync(RefreshRequestDto request)
        {
            // Validate & revoke old refresh token
            var userId = await _refreshRepo.ValidateAndRevokeAsync(request.RefreshToken);

            var user = await _userRepo.GetByIdAsync(userId);

            if (user == null || user.IsBlocked || !user.IsActive)
                throw new ArgumentException("User invalid");

            var tokens = await GenerateTokens(user);

            return GeneralResponseDto<AuthResponseDto>.Success(200,

                "Token refreshed successfully"  , tokens


            );
        }
        public async Task<GeneralResponseDto<string>> LogoutAsync(RefreshRequestDto request)
        {
            await _refreshRepo.LogoutAsync(request.RefreshToken);

            return GeneralResponseDto<string>.Success(201,
                "Logout successful"
                
            );
        }
        public async Task<GeneralResponseDto<MeResponseDto>> GetMeAsync( Guid userId,Guid? tenantId)
        {
            var user = await _userRepo.GetByIdAsync(userId);

            if (user == null || user.IsBlocked || !user.IsActive)
                throw new ArgumentException("User invalid");

            var profile = await _userRepo.GetProfileAsync(userId, tenantId);

            return GeneralResponseDto<MeResponseDto>.Success(
                200,
                "Profile fetched successfully",
                profile
            );
        }

    }

}
