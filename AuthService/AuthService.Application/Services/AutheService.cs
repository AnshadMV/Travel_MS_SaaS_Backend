using AuthService.Application.DTOs.AuthDto;
using AuthService.Application.DTOs.GeneralDto.AuthService.Application.DTOs;
using AuthService.Application.Interfaces.IRepositories;
using AuthService.Application.Interfaces.IServices;
using AuthService.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.Services
{
    public class AutheService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IRefreshTokenRepository _refreshRepo;
        private readonly IConfiguration _config;

        public AutheService(
            IUserRepository userRepo,
            IRefreshTokenRepository refreshRepo,
            IConfiguration config)
        {
            _userRepo = userRepo;
            _refreshRepo = refreshRepo;
            _config = config;
        }



        public async Task<GeneralResponseDto<AuthResponseDto>> LoginAsync(LoginRequestDto request)
        {
            var user = await _userRepo.GetByEmailAsync(request.Email);

            if (user == null || user.IsBlocked)
                throw new Exception("Invalid credentials");

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                throw new Exception("Invalid credentials");

            var tokens = await GenerateTokens(user);

            return GeneralResponseDto<AuthResponseDto>.Success(
                tokens,
                "Login successful",
                200
            );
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
                Expires = DateTime.UtcNow.AddMinutes(15),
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
