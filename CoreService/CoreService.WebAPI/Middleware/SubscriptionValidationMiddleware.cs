
using CoreService.Application.DTOs.CacheDto;
using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using CoreService.Application.Interfaces.IServices;
using CoreService.Infrastructure.Dapper;
using Dapper;
using System.Text.Json;

namespace CoreService.WebAPI.Middleware;

public class SubscriptionValidationMiddleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next;

    private static readonly string[] _subscriptionFreePaths =
    [
        "/api/auth",
        "/api/tenant/email"
    ];

    private static readonly TimeSpan CacheExpiry = TimeSpan.FromMinutes(5);

    public async Task InvokeAsync(
        HttpContext context,
        DapperContext db,
        IRedisCacheService redisCache)
    {
        if (!context.User.Identity?.IsAuthenticated ?? true)
        {
            await _next(context);
            return;
        }

        var tenantClaim = context.User.FindFirst("tenantId")?.Value;
        if (string.IsNullOrEmpty(tenantClaim))
        {
            await _next(context);
            return;
        }

        var path = context.Request.Path.Value?.ToLower() ?? "";
        if (_subscriptionFreePaths.Any(p => path.StartsWith(p)))
        {
            await _next(context);
            return;
        }

        if (!Guid.TryParse(tenantClaim, out var tenantId))
        {
            await WriteForbidden(context, "Invalid tenant context");
            return;
        }

        var cacheKey = $"tenant:subscription:{tenantId}";

        var cached = await redisCache.GetAsync<SubscriptionCacheDto>(cacheKey);

        if (cached is null)
        {
            using var connection = db.CreateConnection();
            var sql = @"
                SELECT ts.PlanEndOn, ts.IsActive
                FROM TenantSubscriptions ts
                WHERE ts.TenantId  = @TenantId
                  AND ts.IsDeleted = 0
                  AND ts.IsActive  = 1
                ORDER BY ts.CreatedOn DESC
                OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY";

            var sub = await connection.QueryFirstOrDefaultAsync<SubscriptionCacheDto>(
                sql, new { TenantId = tenantId });

            if (sub is null)
            {
                await WriteForbidden(context, "No active subscription found");
                return;
            }

            sub.CachedAt = DateTime.UtcNow;
            await redisCache.SetAsync(cacheKey, sub, CacheExpiry);
            cached = sub;
        }

        if (cached.PlanEndOn < DateTime.UtcNow)
        {
            await WriteForbidden(context, "Subscription has expired. Please renew your plan.");
            return;
        }

        await _next(context);
    }

    private static async Task WriteForbidden(HttpContext context, string message)
    {
        context.Response.StatusCode = 403;
        context.Response.ContentType = "application/json";
        var response = GeneralResponseDto<object>.Failure(403, message);
        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}