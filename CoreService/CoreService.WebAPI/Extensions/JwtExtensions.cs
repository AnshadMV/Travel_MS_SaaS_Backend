// ================================================================
//  JwtExtensions.cs
//  Path: CoreService.WebAPI/Extensions/JwtExtensions.cs
//  Registers: JWT Bearer Authentication + custom 401/403 responses
// ================================================================

namespace CoreService.WebAPI.Extensions
{
    using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.IdentityModel.Tokens;
    using System.Security.Claims;
    using System.Text;

    public static class JwtExtensions
    {
        public static IServiceCollection AddJwtAuthentication(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var jwtKey = configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("Jwt:Key is missing in configuration");

            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.RequireHttpsMetadata = false;
                    options.SaveToken = true;

                    // ── Custom JSON responses for 401 / 403
                    options.Events = new JwtBearerEvents
                    {
                        OnChallenge = async context =>
                        {
                            context.HandleResponse();

                            context.Response.StatusCode = 401;
                            context.Response.ContentType = "application/json";

                            var response = GeneralResponseDto<object>.Failure(
                                401, "Unauthorized access");

                            await context.Response.WriteAsync(
                                System.Text.Json.JsonSerializer.Serialize(response));
                        },

                        OnForbidden = async context =>
                        {
                            context.Response.StatusCode = 403;
                            context.Response.ContentType = "application/json";

                            var response = GeneralResponseDto<object>.Failure(
                                403, "Forbidden: You do not have permission");

                            await context.Response.WriteAsync(
                                System.Text.Json.JsonSerializer.Serialize(response));
                        }
                    };

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        RoleClaimType = ClaimTypes.Role,
                        NameClaimType = ClaimTypes.Email,
                        ValidIssuer = configuration["Jwt:Issuer"],  // ← "TravelERP"
                        ValidAudience = configuration["Jwt:Audience"],// ← "TravelERPClients"
                        ClockSkew = TimeSpan.Zero,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtKey))
                    };
                });

            services.AddAuthorization();

            return services;
        }
    }
}