using TenantService.WebAPI.Extensions;
using TenantService.WebAPI.Health;
using TenantService.WebAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

builder.Services.AddControllers();
builder.Services.AddSwaggerWithAuth();
builder.Services.AddApplicationServices(builder.Configuration);

// Add CORS policy
builder.Services.AddCors(opt =>
    opt.AddPolicy("ServiceCors", policy =>
        policy
            .WithOrigins(
                "http://localhost:3000",
                "https://localhost:7144",
                "http://localhost:5000",
                "http://localhost:5001",
                "http://localhost:5002",
                "https://localhost:7050",
                "https://localhost:7068"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()));
builder.Services.AddHealthChecks()
    .AddCheck<SqlConnectionHealthCheck>("SqlDatabase",
        failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Unhealthy,
        tags: ["database"]);
builder.Services.AddSingleton<SqlConnectionHealthCheck>();

var app = builder.Build();

app.UseSwaggerIfDev();
app.MapHealthChecks("/tenant/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    AllowCachingResponses = false,
    ResponseWriter = WriteServiceHealthResponse
}).AllowAnonymous();
app.UseHttpsRedirection();                   
app.UseCors("ServiceCors");                
app.UseMiddleware<GlobalExceptionMiddleware>(); 
app.UseRouting();                           
app.UseMiddleware<GatewayAuthMiddleware>();     
app.UseAuthorization();                        
app.MapControllers();
static async Task WriteServiceHealthResponse(
    HttpContext context,
    Microsoft.Extensions.Diagnostics.HealthChecks.HealthReport report)
{
    context.Response.ContentType = "application/json";
    context.Response.StatusCode = report.Status ==
        Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Healthy ? 200 : 503;

    var result = new
    {
        status = report.Status.ToString(),
        timestamp = DateTime.UtcNow,
        checks = report.Entries.Select(e => new
        {
            name = e.Key,
            status = e.Value.Status.ToString(),
            description = e.Value.Description,
            duration = e.Value.Duration.TotalMilliseconds + "ms",
            error = e.Value.Exception?.Message
        })
    };

    await context.Response.WriteAsync(
        System.Text.Json.JsonSerializer.Serialize(result, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true,
            DefaultIgnoreCondition =
                System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        }));
}


app.Run();
