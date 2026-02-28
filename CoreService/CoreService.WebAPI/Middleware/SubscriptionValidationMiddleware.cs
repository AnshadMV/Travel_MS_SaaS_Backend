using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using CoreService.Infrastructure.Dapper;
using Dapper;
using System.Text.Json;

namespace CoreService.WebAPI.Middleware;

public class SubscriptionValidationMiddleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next;

    public async Task InvokeAsync(HttpContext context, DapperContext db)
    {
        if (!context.User.Identity?.IsAuthenticated ?? true)
        {
            await _next(context);
            return;
        }

        var tenantClaim = context.User.FindFirst("tenantId")?.Value;

        // Platform user → skip
        if (string.IsNullOrEmpty(tenantClaim))
        {
            await _next(context);
            return;
        }
        var path = context.Request.Path.Value?.ToLower() ?? "";
        if (path.StartsWith("/api/auth") ||
            path.StartsWith("/api/tenant/email/send-otp") ||
            path.StartsWith("/api/tenant/email/verify-otp") ||
            path.StartsWith("/swagger"))
        {
            await _next(context);
            return;
        }
        if (!Guid.TryParse(tenantClaim, out var tenantId))
        {
            await WriteForbidden(context, "Invalid tenant");
            return;
        }

        using var connection = db.CreateConnection();

        var sql = @"
    SELECT TOP 1 s.PlanEndOn
    FROM TenantSubscriptions s
    INNER JOIN Tenants t ON s.TenantId = t.Id
    WHERE s.TenantId = @TenantId
    AND s.IsActive = 1
    AND s.IsDeleted = 0
    AND s.StatusId = 1
    AND t.IsActive = 1
    AND t.IsDeleted = 0
    ORDER BY s.PlanEndOn DESC";

        var planEndOn = await connection.QueryFirstOrDefaultAsync<DateTime?>(
            sql,
            new { TenantId = tenantId });

        if (planEndOn == null || planEndOn < DateTime.UtcNow)
        {
            await WriteForbidden(context, "Subscription expired or inactive");
            return;
        }

        await _next(context);
    }

    private static async Task WriteForbidden(HttpContext context, string message)
    {
        context.Response.StatusCode = 403;
        context.Response.ContentType = "application/json";

        var response = GeneralResponseDto<object>.Failure(403, message);

        await context.Response.WriteAsync(
            System.Text.Json.JsonSerializer.Serialize(response));
    }
}

