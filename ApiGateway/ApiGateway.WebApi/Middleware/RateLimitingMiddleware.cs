// ──────────────────────────────────────────────────────────────────────
// File : ApiGateway.WebApi/Middleware/RateLimitingMiddleware.cs
// Role : Middleware
// ──────────────────────────────────────────────────────────────────────

using ApiGateway.WebApi.DTOs;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace ApiGateway.WebApi.Middleware
{
    public class RateLimitingMiddleware(
        RequestDelegate next,
        IDistributedCache cache,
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

            // Get current count from Redis
            var countBytes = await cache.GetAsync(key);
            var count = countBytes is not null
                ? int.Parse(System.Text.Encoding.UTF8.GetString(countBytes))
                : 0;

            count++;

            // Store back with 1-minute sliding window
            await cache.SetAsync(
                key,
                System.Text.Encoding.UTF8.GetBytes(count.ToString()),
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1)
                });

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