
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
            services.AddScoped<DapperContext>();
            services.AddHttpContextAccessor();   //IP/Device capturing

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<ITenantRepository, TenantRepository>();
            services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
            services.AddScoped<IStaffRepository, StaffRepository>();
            services.AddScoped<IPlatformUserRepository, PlatformUserRepository>();
            services.AddScoped<IPermissionRepository, PermissionRepository>();
            services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
            services.AddScoped<IDefaultRolePermissionRepository, DefaultRolePermissionRepository>();
            services.AddScoped<IAuditRepository, AuditRepository>();

            services.AddScoped<IAuthService, AutheService>();
            services.AddScoped<ITenantService, TenantService>();
            services.AddScoped<ISubscriptionService, SubscriptionService>();
            services.AddScoped<IStaffService, StaffService>();
            services.AddScoped<IPlatformUserService, PlatformUserService>();
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddScoped<IRolePermissionService, RolePermissionService>();
            services.AddScoped<IDefaultRolePermissionService, DefaultRolePermissionService>();
            services.AddScoped<IAuditService, AuditService>();

            return services;
        }
    }
}