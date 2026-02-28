using ApiGateway.WebApi.DTOs;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace ApiGateway.WebApi.Middleware
{
    public class RateLimitingMiddleware(
        RequestDelegate next,
        IMemoryCache cache,
        ILogger<RateLimitingMiddleware> logger)
    {
        private const int IpLimitPerMinute = 100;
        private const int TenantLimitPerMinute = 500;

        public async Task InvokeAsync(HttpContext context)
        {
            var tenantId = context.Request.Headers["X-Tenant-Id"].FirstOrDefault();
            string key;
            int limit;

            if (!string.IsNullOrEmpty(tenantId))
            {
                key = $"rl:tenant:{tenantId}";
                limit = TenantLimitPerMinute;
            }
            else
            {
                var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                key = $"rl:ip:{ip}";
                limit = IpLimitPerMinute;
            }

            var count = cache.GetOrCreate(key, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                return 0;
            });

            count++;
            cache.Set(key, count, TimeSpan.FromMinutes(1));

            if (count > limit)
            {
                logger.LogWarning("Rate limit exceeded: {Key}", key);
                context.Response.StatusCode = 429;
                context.Response.ContentType = "application/json";
                context.Response.Headers["Retry-After"] = "60";
                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(
                        GatewayResponseDto<object>.Failure(429, "Too many requests. Please slow down.")));
                return;
            }

            await next(context);
        }
    }
}