// ================================================================
//  ServiceExtensions.cs
//  Path: AuthService.WebAPI/Extensions/ServiceExtensions.cs
//  Registers: Dapper, Repositories, Application Services
// ================================================================

namespace AuthService.WebAPI.Extensions
{
    using AuthService.Application.Interfaces.IRepositories;
    using AuthService.Application.Interfaces.IServices;
    using AuthService.Application.Services;
    using AuthService.Infrastructure.Dapper;
    using AuthService.Infrastructure.Repositories;

    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services)
        {
            // ── Infrastructure
            services.AddScoped<DapperContext>();

            // ── Repositories
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<ITenantRepository, TenantRepository>();

            // ── Application Services
            services.AddScoped<IAuthService, AutheService>();
            services.AddScoped<ITenantService, TenantService>();

            return services;
        }
    }
}