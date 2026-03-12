
using CoreService.Application.DTOs.CacheDto;
using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using CoreService.Application.Interfaces.IServices;
using CoreService.Infrastructure.Dapper;
using Dapper;
using System.Text.Json;

namespace CoreService.WebAPI.Middleware
{
    public class TenantGuardMiddleware(
        RequestDelegate next,
        ILogger<TenantGuardMiddleware> logger)
    {
        private readonly RequestDelegate _next = next;
        private static readonly string[] _unverifiedAllowedPaths =
        [
            "/api/auth",
            "/api/tenant/email/send-otp",
            "/api/tenant/email/verify-otp"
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

            if (!Guid.TryParse(tenantClaim, out var tenantId))
            {
                await WriteForbidden(context, "Invalid tenant identifier in token");
                return;
            }

            var cacheKey = $"tenant:status:{tenantId}";

            // ── Try Redis first ───────────────────────────────────
            var cached = await redisCache.GetAsync<TenantCacheDto>(cacheKey);

            if (cached is null)
            {
                // ── Cache miss → hit DB ───────────────────────────
                using var connection = db.CreateConnection();
                var sql = @"
                    SELECT t.IsDeleted, t.IsActive, t.IsVerified
                    FROM Tenants t
                    WHERE t.Id = @TenantId";

                var tenant = await connection.QueryFirstOrDefaultAsync<TenantCacheDto>(
                    sql, new { TenantId = tenantId });

                if (tenant is null)
                {
                    await WriteForbidden(context, "Tenant not found");
                    return;
                }

                tenant.CachedAt = DateTime.UtcNow;
                await redisCache.SetAsync(cacheKey, tenant, CacheExpiry);
                cached = tenant;

                logger.LogDebug("TenantGuard: cache MISS for {TenantId} — loaded from DB", tenantId);
            }
            else
            {
                logger.LogDebug("TenantGuard: cache HIT for {TenantId}", tenantId);
            }

            // ── Guards (same logic as before, now from cache) ─────
            if (cached.IsDeleted)
            {
                await WriteForbidden(context, "Tenant not found");
                return;
            }

            if (!cached.IsActive)
            {
                logger.LogWarning("TenantGuard: TenantId {TenantId} is suspended", tenantId);
                await WriteForbidden(context, "Tenant is suspended or inactive");
                return;
            }

            if (!cached.IsVerified)
            {
                var path = context.Request.Path.Value?.ToLower() ?? "";
                if (!_unverifiedAllowedPaths.Any(p => path.StartsWith(p)))
                {
                    logger.LogWarning("TenantGuard: TenantId {TenantId} is not verified", tenantId);
                    await WriteForbidden(context, "Tenant email is not verified. Please verify your email first.");
                    return;
                }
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
}