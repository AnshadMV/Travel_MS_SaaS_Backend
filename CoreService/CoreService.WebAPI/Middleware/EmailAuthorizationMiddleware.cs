using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using CoreService.Infrastructure.Dapper;
using Dapper;
using System.Text.Json;

namespace CoreService.WebAPI.Middleware;

public class EmailAuthorizationMiddleware
{
    private readonly RequestDelegate _next;

    public EmailAuthorizationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, DapperContext dbContext)
    {
        
        var endpoint = context.GetEndpoint();

        // Skip if no [Authorize]
        if (endpoint?.Metadata.GetMetadata<Microsoft.AspNetCore.Authorization.IAuthorizeData>() == null)
        {
            await _next(context);
            return;
        }

        if (!context.User.Identity?.IsAuthenticated ?? true)
        {
            await _next(context);
            return;
        }

        // Skip AuthController endpoints
        var path = context.Request.Path.Value?.ToLower();
        if (path != null && path.StartsWith("/api/auth"))
        {
            await _next(context);
            return;
        }
        var userIdClaim = context.User.FindFirst("userId")?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
        {
            await WriteForbidden(context, "Invalid token");
            return;
        }

        var userId = Guid.Parse(userIdClaim);
        var tenantClaim = context.User.FindFirst("tenantId")?.Value;

        Guid? tenantId = string.IsNullOrEmpty(tenantClaim)
    ? null
    : Guid.Parse(tenantClaim);

        if (!string.IsNullOrEmpty(tenantClaim))
        {
            tenantId = Guid.Parse(tenantClaim);
        }

        var controller = context.GetRouteData().Values["controller"]?.ToString();
        var action = context.GetRouteData().Values["action"]?.ToString();
        var method = context.Request.Method;

        using var connection = dbContext.CreateConnection();

        var sql = @"
    SELECT COUNT(1)
    FROM UserRoles ur
    INNER JOIN Roles r ON ur.RoleId = r.Id
    INNER JOIN RolePermissions rp ON r.Id = rp.RoleId
    INNER JOIN Permissions p ON rp.PermissionId = p.Id
    WHERE ur.UserId = @UserId

AND (
    ur.TenantId IS NULL      
    OR ur.TenantId = @TenantId 
)

    AND p.ControllerName = @Controller
    AND p.ActionName = @Action
    AND p.HttpMethod = @Method
    AND ur.IsDeleted = 0
    AND r.IsDeleted = 0
    AND rp.IsDeleted = 0
    AND p.IsDeleted = 0
    ";

        var allowed = await connection.ExecuteScalarAsync<int>(sql, new
        {
            UserId = userId,
            Controller = controller,
            TenantId = tenantId,
            Action = action,
            Method = method
        });

        if (allowed == 0)
        {
            await WriteForbidden(context, "Access denied");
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
