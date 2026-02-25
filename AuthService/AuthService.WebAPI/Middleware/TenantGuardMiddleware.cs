namespace AuthService.WebAPI.Middleware
{
    using AuthService.Application.DTOs.GeneralDto.AuthService.Application.DTOs;
    using AuthService.Infrastructure.Dapper;
    using Dapper;
    using System.Text.Json;

    public class TenantGuardMiddleware(
        RequestDelegate next,
        ILogger<TenantGuardMiddleware> logger)
    {
        private readonly RequestDelegate _next = next;
        private readonly ILogger<TenantGuardMiddleware> _logger = logger;
        private static readonly string[] _unverifiedAllowedPaths =
[
    "/api/auth",
    "/api/tenant/email/send-otp",
    "/api/tenant/email/verify-otp"
];
        public async Task InvokeAsync(HttpContext context, DapperContext db)
        {
            // ── 1. Skip if not authenticated (let auth middleware handle it)
            if (!context.User.Identity?.IsAuthenticated ?? true)
            {
                await _next(context);
                return;
            }

            // ── 2. Skip if no tenantId claim (PlatformSuperAdmin / platform users)
            var tenantClaim = context.User.FindFirst("tenantId")?.Value;
            if (string.IsNullOrEmpty(tenantClaim))
            {
                await _next(context);
                return;
            }

            // ── 3. TenantId must be a valid GUID
            if (!Guid.TryParse(tenantClaim, out var tenantId))
            {
                await WriteForbidden(context, "Invalid tenant identifier in token");
                return;
            }

            using var connection = db.CreateConnection();

            // ── 4. Single query — fetch all 3 checks at once (1 DB round trip)
            var sql = @"
                SELECT
                    t.IsDeleted,
                    t.IsActive,
                    t.IsVerified
                FROM Tenants t
                WHERE t.Id = @TenantId";

            var tenant = await connection.QueryFirstOrDefaultAsync<TenantStatusResult>(
                sql, new { TenantId = tenantId });

            // ── CHECK A: Tenant must exist and not be soft-deleted
            if (tenant == null || tenant.IsDeleted)
            {
                _logger.LogWarning(
                    "TenantGuard: TenantId {TenantId} not found or deleted", tenantId);
                await WriteForbidden(context, "Tenant not found");
                return;
            }

            // ── CHECK B: Tenant must be active (IsActive = 1)
            if (!tenant.IsActive)
            {
                _logger.LogWarning(
                    "TenantGuard: TenantId {TenantId} is inactive/suspended", tenantId);
                await WriteForbidden(context, "Tenant is suspended or inactive");
                return;
            }

            // ── CHECK C: Tenant must be verified (IsVerified = 1)
            if (!tenant.IsVerified)
            {
                var path = context.Request.Path.Value?.ToLower() ?? "";
                if (!_unverifiedAllowedPaths.Any(p => path.StartsWith(p)))
                {
                    _logger.LogWarning("TenantGuard: TenantId {TenantId} is not verified", tenantId);
                    await WriteForbidden(context, "Tenant email is not verified. Please verify your email first.");
                    return;
                }
            }


            // ── All checks passed — continue pipeline
            await _next(context);
        }

        private static async Task WriteForbidden(HttpContext context, string message)
        {
            context.Response.StatusCode = 403;
            context.Response.ContentType = "application/json";

            var response = GeneralResponseDto<object>.Failure(403, message);

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }

        private sealed class TenantStatusResult
        {
            public bool IsDeleted { get; set; }
            public bool IsActive { get; set; }
            public bool IsVerified { get; set; }
        }
    }
}

