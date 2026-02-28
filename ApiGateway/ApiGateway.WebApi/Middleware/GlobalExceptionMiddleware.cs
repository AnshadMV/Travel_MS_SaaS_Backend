using ApiGateway.WebApi.DTOs;
using System.Text.Json;

namespace ApiGateway.WebApi.Middleware
{
    public class GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unhandled gateway exception on {Path}", context.Request.Path);

                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";

                var response = GatewayResponseDto<object>.Failure(500, "Gateway error. Please try again.");
                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }
}