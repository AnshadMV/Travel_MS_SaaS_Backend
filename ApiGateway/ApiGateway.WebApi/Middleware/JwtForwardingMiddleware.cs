using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace ApiGateway.WebApi.Middleware
{
    /// <summary>
    /// Validates JWT once at the gateway.
    /// Extracts userId / tenantId / role → forwards as X- headers to downstream services.
    /// Downstream services TRUST these headers instead of re-validating JWT.
    /// </summary>
    public class JwtForwardingMiddleware(
        RequestDelegate next,
        IConfiguration config)
    {
        private static readonly string[] _publicPaths =
        [
            "/api/auth/login",
            "/api/auth/refresh",
            "/api/auth/logout",
            "/gateway/health",
            "/swagger",
            "/favicon.ico"
        ];

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower() ?? "";

            // Skip JWT for public routes
            if (_publicPaths.Any(p => path.StartsWith(p)))
            {
                ForwardGatewaySecret(context, config);
                await next(context);
                return;
            }

            // Validate JWT
            var result = await context.AuthenticateAsync("Bearer");
            if (!result.Succeeded)
            {
                context.Response.StatusCode = 401;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(
                    """{"success":false,"statusCode":401,"message":"Unauthorized. Invalid or missing token."}""");
                return;
            }

            var principal = result.Principal!;

            // Forward claims as trusted headers
            var userId = principal.FindFirstValue("userId");
            var tenantId = principal.FindFirstValue("tenantId");
            var role = principal.FindFirstValue(ClaimTypes.Role)
                        ?? principal.FindFirstValue("role");

            if (!string.IsNullOrEmpty(userId))
                context.Request.Headers["X-User-Id"] = userId;

            if (!string.IsNullOrEmpty(tenantId))
                context.Request.Headers["X-Tenant-Id"] = tenantId;

            if (!string.IsNullOrEmpty(role))
                context.Request.Headers["X-User-Role"] = role;

            context.User = principal;

            // Always forward the internal gateway secret
            ForwardGatewaySecret(context, config);

            await next(context);
        }

        // Downstream services verify this secret to reject direct bypass calls
        private static void ForwardGatewaySecret(HttpContext context, IConfiguration config)
        {
            var secret = config["GatewaySecret"];
            if (!string.IsNullOrEmpty(secret))
                context.Request.Headers["X-Gateway-Secret"] = secret;
        }
    }
}