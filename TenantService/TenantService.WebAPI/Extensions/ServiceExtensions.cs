namespace TenantService.WebAPI.Extensions
{
    using TenantService.Application.Interfaces.IRepositories;
    using TenantService.Application.Interfaces.IServices;
    using TenantService.Application.Services;
    using TenantService.Infrastructure.Dapper;
    using TenantService.Infrastructure.Repositories;
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<DapperContext>();

            // Repositories
            services.AddScoped<IPackageRepository, PackageRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IVendorRepository, VendorRepository>();
            services.AddScoped<ITravelerRepository, TravelerRepository>();
            services.AddScoped<ITripRepository, TripRepository>();
            services.AddScoped<IInvoiceRepository, InvoiceRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();

            // Services
            services.AddScoped<IPackageService, PackageService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IVendorService, VendorService>();
            services.AddScoped<ITravelerService, TravelerService>();
            services.AddScoped<ITripService, TripService>();
            services.AddScoped<IInvoiceService, InvoiceService>();
            services.AddScoped<IPaymentService, PaymentService>();

            return services;
        }
    }
}