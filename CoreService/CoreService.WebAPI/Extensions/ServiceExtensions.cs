
namespace CoreService.WebAPI.Extensions
{
    using CoreService.Application.Interfaces.IRepositories;
    using CoreService.Application.Interfaces.IServices;
    using CoreService.Application.Services;
    using CoreService.Infrastructure.Dapper;
    using CoreService.Infrastructure.Repositories;
    using CoreService.Infrastructure.Email;
    using Microsoft.Extensions.Options;
    using CoreService.Infrastructure.Service;

    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services, IConfiguration configuration)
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



            // OTP + Email related services 
            services.AddScoped<IOtpRepository, OtpRepository>();
            services.AddScoped<IOtpService, OtpService>();
            services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
            services.AddScoped<IEmailService, SmtpEmailService>();



            services.Configure<OAuthSettings>(
    configuration.GetSection("OAuth"));              

            services.AddHttpClient<IGoogleAuthProvider, GoogleAuthProvider>(); 

            services.AddScoped<IOAuthService, OAuthService>();  
            return services;
        }
    }
}