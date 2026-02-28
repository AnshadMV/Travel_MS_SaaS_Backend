using TenantService.WebAPI.Extensions;
using TenantService.WebAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSwaggerWithAuth();
builder.Services.AddApplicationServices(builder.Configuration);

var app = builder.Build();
app.UseSwaggerIfDev();
app.UseHttpsRedirection();
app.UseRouting();
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseMiddleware<GatewayAuthMiddleware>();
app.MapControllers();
app.Run();
