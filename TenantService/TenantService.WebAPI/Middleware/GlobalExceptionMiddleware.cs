namespace TenantService.WebAPI.Middleware
{
    using TenantService.Application.DTOs.Common;
    using System.Text.Json;
    public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try { await next(context); }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unhandled exception");
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(
                    GeneralResponseDto<object>.Failure(500, "An unexpected error occurred.")));
            }
        }
    }
}