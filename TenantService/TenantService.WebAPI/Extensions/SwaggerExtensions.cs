namespace TenantService.WebAPI.Extensions
{
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwaggerWithAuth(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new() { Title = "TenantService API", Version = "v1" });
                c.AddSecurityDefinition("Bearer", new()
                {
                    Name = "Authorization",
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header
                });
                c.AddSecurityRequirement(new()
                {
                    [new() { Reference = new() { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "Bearer" } }] = []
                });
                c.AddServer(new() { Url = "https://localhost:7144", Description = "Via API Gateway (HTTPS)" });
                c.AddServer(new() { Url = "http://localhost:5000", Description = "Via API Gateway (HTTP)" });
            });
            return services;
        }
        public static WebApplication UseSwaggerIfDev(this WebApplication app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "TenantService v1"); c.RoutePrefix = "swagger"; });
            return app;
        }
    }
}